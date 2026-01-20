using System.IO;
using System.Windows.Controls;
using System.Windows.Input;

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

        private void OpenFile(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock tb && File.Exists(tb.Text))
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = tb.Text,
                        UseShellExecute = true
                    });
            }
        }

    }
}
