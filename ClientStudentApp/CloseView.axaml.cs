using Avalonia;
using Avalonia.Controls;
using MyApp.Proxy;
using MyApp.SetRegistry;
using Avalonia.Controls.ApplicationLifetimes;

namespace YourNamespace
{
    public partial class CloseView : UserControl
    {
        public CloseView()
        {
            InitializeComponent();
        }

        private void OnNavigateToCloseApp(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            SetRegistry.CopilotUnSet();
            Proxy.UnSetProxy();
            var mainWindow = (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
            mainWindow?.Close();
        }
    }
}