using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.Win32;
using MyApp.Proxy;
using System;
using System.Linq;

namespace YourNamespace
{
    public partial class StartView : UserControl
    {

        private string selectsubject = "";
        private string selectcontainer = "";
        private string port = "";
        private string username = "";

        public StartView()
        {
            InitializeComponent();

            DataContext = new StartViewModel();

            //var platformMessage = $"Running on {PlatformInfo.CurrentPlatform}";
            //this.Content = new TextBlock { Text = platformMessage };
        }

        public StartView(string user)
        {
            InitializeComponent();
            username = user;
            Console.WriteLine($"StartView: {username}");
            DataContext = new StartViewModel();
        }

        private void OnNavigateToMainView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var mainWindow = (Window)this.VisualRoot;
            mainWindow.Content = new HomeView();
        }

        private void OnNavigateToTestView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var SubjectData = this.DataContext as StartViewModel;

            if (SubjectData != null)
            {
                selectsubject = SubjectData.SelectedContainerJpName;
                selectcontainer = SubjectData.SelectedContainerName;
                port = SubjectData.SelectedContainerPorts;
            }

            var mainWindow = (Window)this.VisualRoot;
            Proxy.SetProxy(port);
            mainWindow.Content = new TestWaitView(selectsubject, selectcontainer, port, username);

        }
    }
}
