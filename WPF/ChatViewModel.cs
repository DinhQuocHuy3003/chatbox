using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WPF;
public class MessageItem
{
    public string UserName { get; set; } = "";
    public string Content { get; set; } = "";

    public bool IsImage =>
        Content.StartsWith("https://firebasestorage.googleapis.com");

    public bool IsText => !IsImage;
}
public class ChatViewModel : INotifyPropertyChanged
{
    private HubConnection _connection;
    public string  CurrentUserName { get; }
    public Guid UserId { get; }
    public string UserName { get; }
    public ObservableCollection<MessageItem> Messages { get; } = new();
    public ObservableCollection<string> Emojis { get; } = new()
    {
        "😀", "😂", "😍", "😎", "😭",
        "👍", "👎", "❤️", "🔥", "🎉"
    };
    private string _messageText;
    public string MessageText
    {
        get => _messageText;
        set
        {
            _messageText = value;
            OnPropertyChanged();
        }
    }

    public ICommand SendCommand { get; }
    public ICommand AddImageCommand { get; }
    public ICommand AddEmojiCommand { get; }
    public ChatViewModel(string userName)
    {
        CurrentUserName = Environment.UserName;
        UserName = userName;
        SendCommand = new RelayCommand(async () => await Send());
        AddImageCommand = new RelayCommand(UploadImageAsync);
        AddEmojiCommand = new RelayCommand<string>(AddEmoji);
        _ = InitSignalRAsync();
    }
    public static bool IsImageMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return false;

        return message.StartsWith("https://firebasestorage.googleapis.com")
            || message.EndsWith(".png")
            || message.EndsWith(".jpg")
            || message.EndsWith(".jpeg")
            || message.EndsWith(".webp");
    }

    private async Task UploadImageAsync()
    {
        var dlg = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Image (*.png;*.jpg)|*.png;*.jpg"
        };

        if (dlg.ShowDialog() != true) return;

        using var client = new HttpClient();
        using var form = new MultipartFormDataContent();

        var bytes = File.ReadAllBytes(dlg.FileName);
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

        form.Add(fileContent, "file", Path.GetFileName(dlg.FileName));

        var res = await client.PostAsync(
            "http://10.87.41.19:5000/api/User/image",
            form
        );
        res.EnsureSuccessStatusCode();
        var result =
       await res.Content.ReadFromJsonAsync<ImageUploadResponse>();
        var imageUrl = result!.ImageUrl;

        // gửi link qua SignalR
        await _connection.InvokeAsync("SendMessage", UserName, imageUrl);
    }
    public class ImageUploadResponse
    {
        public string ImageUrl { get; set; } = null!;
    }
    private async Task Send()
    {
        if (_connection == null)
            return;
        if (_connection.State != HubConnectionState.Connected)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(MessageText))
            return;

        await _connection.InvokeAsync(
            "SendMessage",
            UserName,
            MessageText
        );

        MessageText = "";
    }

    private async void AddEmoji(string emoji)
    {
        if (_connection == null ||
        _connection.State != HubConnectionState.Connected)
            return;

        await _connection.InvokeAsync(
            "SendMessage",
            UserName,
            emoji
        );
    }
    private async Task InitSignalRAsync()
    {
        try
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("http://10.87.41.19:5000/chat", options =>
                {
                    options.Transports =
                        HttpTransportType.LongPolling;
                })
                .WithAutomaticReconnect()
                .Build();

            _connection.On<string, string>("ReceiveMessage", (user, message) =>
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    Messages.Add(new MessageItem
                    {
                        UserName = user,
                        Content = message
                    });
                });
            });

            await _connection.StartAsync();
        }
        catch (Exception ex)
        {
            
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string name = null!)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}


