using Avalonia.Controls;
using Avalonia.Threading;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace YourNamespace
{
    public partial class LoginView : UserControl
    {
        private string username;
        public LoginView()
        {
            InitializeComponent();

            var viewModel = new LoginViewModel();

            // イベントハンドラを登録
            viewModel.LoginCompleted += HandleLoginToStartView;
            viewModel.LoginFailureFunction += LoginFailureFunction;

            DataContext = viewModel;
        }

        private void Login(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var viewModel = this.DataContext as LoginViewModel;
            viewModel.LoginCommand.Execute(Unit.Default);
        }

        // ログイン成功時の処理
        private void HandleLoginToStartView(object sender, EventArgs e) // 戻り値をvoidに戻します
        {
            // 非同期処理を開始
            _ = HandleLoginToStartViewAsync(); // 非同期メソッドの呼び出し
        }

        // ログイン成功時の処理
        private async Task HandleLoginToStartViewAsync()
        {
            var LoginData = this.DataContext as LoginViewModel;

            if (LoginData != null)
            {
                username = LoginData.Username;
            }

            // UI スレッドでメインウィンドウのコンテンツを変更
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                var mainWindow = (Window)this.VisualRoot;
                mainWindow.Content = new StartView(username);
            });
        }

        private void LoginFailureFunction()
        {
            LoginMessage.Text = "ユーザ名またはパスワードが違います";
        }
    }
}