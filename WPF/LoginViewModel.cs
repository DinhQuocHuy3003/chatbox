using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using WPF;
using WPF.Pages;

public class LoginViewModel : INotifyPropertyChanged
{
    private readonly Page _page;

    public LoginViewModel(Page page)
    {
        _page = page;
        LoginCommand = new RelayCommand(async () => await Login());
    }

    private string _userName;
    public string UserName
    {
        get => _userName;
        set
        {
            _userName = value;
            OnPropertyChanged();
        }
    }

    private string _status;
    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            OnPropertyChanged();
        }
    }

    public ICommand LoginCommand { get; }

    private async Task Login()
    {
        if (string.IsNullOrWhiteSpace(UserName))
        {
            Status = "⚠ Vui lòng nhập user name";
            return;
        }

        try
        {
            var service = new Service();
            var userName = await service.LoginAsync(UserName);

            _page.NavigationService?.Navigate(new ChatView(userName));
        }
        catch (Exception ex)
        {
            Status = ex.Message;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string name = null!)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
