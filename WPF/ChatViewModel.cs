using API.Requests;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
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

    public bool IsText => !IsImage && !IsFile;
    public bool IsFile => Content.Contains("/api/User/download/");
    public string FileName => IsFile
        ? System.IO.Path.GetFileName(Content)
        : "";
}

public class ChatViewModel : INotifyPropertyChanged
{
    private HubConnection _connection;
    public string  CurrentUserName { get; }
    public Guid UserId { get; }
    public string UserName { get; }
    Dictionary<string, FileStream> _fileStreams = new();
    Dictionary<string, int> _fileReceived = new();
    Dictionary<string, int> _fileTotals = new();
    Dictionary<string, string> _fileNames = new();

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
    public ICommand AddFileCommand { get; }
    public ICommand SendCommand { get; }
    public ICommand AddImageCommand { get; }
    public ICommand AddEmojiCommand { get; }
    public ICommand OpenFileCommand => new RelayCommand<string>(url =>
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    });

    public ChatViewModel(string userName)
    {
        CurrentUserName = Environment.UserName;
        UserName = userName;
        SendCommand = new RelayCommand(async () => await Send());
        AddImageCommand = new RelayCommand(UploadImageAsync);
        AddEmojiCommand = new RelayCommand<string>(AddEmoji);
        AddFileCommand = new RelayCommand(async () => await UploadFileAsync());
        _ = InitSignalRAsync();
    }

    private async Task UploadFileAsync()
    {
        var dlg = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Chọn file",
            Filter = "All files (*.*)|*.*"
        };

        if (dlg.ShowDialog() != true)
            return;

        var path = dlg.FileName;

        using var fileStream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 1024 * 1024, // 1MB buffer
            useAsync: true
        );

        using var content = new MultipartFormDataContent();

        var streamContent = new StreamContent(fileStream);
        streamContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

        content.Add(streamContent, "file", System.IO.Path.GetFileName(path));

        using var http = new HttpClient
        {
            Timeout = TimeSpan.FromHours(2)
        };

        var response = await http.PostAsync(
            $"http://172.18.192.1:5000/api/User/upload?userName={UserName}",
            content
        );

        response.EnsureSuccessStatusCode();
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

        var bytes = System.IO.File.ReadAllBytes(dlg.FileName);
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

        form.Add(fileContent, "file", System.IO.Path.GetFileName(dlg.FileName));

        var res = await client.PostAsync(
            "http://172.18.192.1:5000/api/User/image",
            form
        );
        res.EnsureSuccessStatusCode();
        var result =
       await res.Content.ReadFromJsonAsync<ImageUploadResponse>();
        var imageUrl = result!.ImageUrl;

        // gửi link qua SignalR
        await _connection.InvokeAsync("SendMessage", new ChatPayload
        {
            UserName = UserName,
            Text = imageUrl
        });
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
            "SendMessage", new ChatPayload
            {
                UserName = UserName,
                Text = MessageText
            });

        MessageText = "";
    }

    private async void AddEmoji(string emoji)
    {
        if (_connection == null ||
        _connection.State != HubConnectionState.Connected)
            return;

        await _connection.InvokeAsync(
         "SendMessage",
         new ChatPayload
         {
             UserName = UserName,
             Text = emoji
         }
     );
    }

    //void HandleFileChunk(ChatPayload payload)
    //{
    //    string fileId = payload.FileId!;
    //    string fileName = payload.FileName!;
    //    int index = payload.ChunkIndex!.Value;
    //    int total = payload.TotalChunks!.Value;
    //    byte[] data = payload.Chunk!;

    //    if (!_fileStreams.ContainsKey(fileId))
    //    {
    //        var saveDir = Path.Combine(
    //            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
    //            "LANChatFiles"
    //        );

    //        Directory.CreateDirectory(saveDir);

    //        var path = Path.Combine(saveDir, fileName);

    //        if (File.Exists(path))
    //        {
    //            var name = Path.GetFileNameWithoutExtension(fileName);
    //            var ext = Path.GetExtension(fileName);
    //            path = Path.Combine(
    //                saveDir,
    //                $"{name}_{Guid.NewGuid().ToString()[..6]}{ext}"
    //            );
    //        }

    //        _fileStreams[fileId] = new FileStream(
    //            path,
    //            FileMode.CreateNew,
    //            FileAccess.Write,
    //            FileShare.None
    //        );

    //        _fileReceived[fileId] = 0;
    //        _fileTotals[fileId] = total;
    //        _fileNames[fileId] = path;
    //    }

    //    _fileStreams[fileId].Write(data, 0, data.Length);
    //    _fileReceived[fileId]++;

    //    if (_fileReceived[fileId] == _fileTotals[fileId])
    //    {
    //        _fileStreams[fileId].Close();

    //        Messages.Add(new MessageItem
    //        {
    //            UserName = payload.UserName,
    //            Content = $"file://{_fileNames[fileId]}"
    //        });

    //        _fileStreams.Remove(fileId);
    //        _fileReceived.Remove(fileId);
    //        _fileTotals.Remove(fileId);
    //        _fileNames.Remove(fileId);
    //    }
    //}



    private async Task InitSignalRAsync()
    {
        try
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("http://172.18.192.1:5000/chat", options =>
                {
                    options.Transports =
                        HttpTransportType.LongPolling;
                })
                .WithAutomaticReconnect()
                .Build();

            _connection.On<ChatPayload>("ReceiveMessage", payload =>
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    if (!string.IsNullOrEmpty(payload.Text))
                    {
                        Messages.Add(new MessageItem
                        {
                            UserName = payload.UserName,
                            Content = payload.Text
                        });
                        return;
                    }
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