using System.Windows.Controls;

namespace WPF.Pages
{
    /// <summary>
    /// Interaction logic for ChatView.xaml
    /// </summary>
    public partial class ChatView : Page
    {
        public string UserName { get; }
        public ChatView(string userName)
        {
            InitializeComponent();
            UserName = userName;
            DataContext = new ChatViewModel(userName);
        }
    }
}
