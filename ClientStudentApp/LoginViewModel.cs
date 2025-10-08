// LoginViewModel.cs
using Avalonia.Controls;
using Avalonia.Threading;
using ReactiveUI;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace YourNamespace
{
    public class LoginViewModel : ReactiveObject
    {
        private string _username;
        private string _password;

        public string Username
        {
            get => _username;
            set
            {
                this.RaiseAndSetIfChanged(ref _username, value);
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                this.RaiseAndSetIfChanged(ref _password, value);
            }
        }

        // ログインボタンが押されたときに実行されるコマンド
        public ReactiveCommand<Unit, Unit> LoginCommand { get; }

        // ログイン失敗イベント定義
        public event Action LoginFailureFunction;

        public LoginViewModel()
        {
            // コマンドの初期化
            LoginCommand = ReactiveCommand.CreateFromTask(async () => await LoginAsync());
        }

        // 認証処理
        private async Task LoginAsync()
        {
            //LoginCompleted?.Invoke(this, EventArgs.Empty); // イベントを発火

            // LDAP サーバーの情報
            string ldapServer = "o-adds101.ad.oit.ac.jp";
            int ldapPort = 389; //389; 636
            string searchBase = "OU=oitusers,DC=ad,DC=oit,DC=ac,DC=jp";

            // LDAP認証用のクラスをインスタンス化（事前に設定したLDAPサーバー情報を使用）
            var ldapAuth = new LdapAuthenticator(ldapServer, ldapPort, searchBase);


            // 入力されたユーザー名とパスワードで認証を試行
            bool isAuthenticated = ldapAuth.Authenticate(_username, _password);

            // 認証結果の処理
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (isAuthenticated)
                {
                    Console.WriteLine("LDAP認証に成功しました。");
                    LoginCompleted?.Invoke(this, EventArgs.Empty); // イベントを発火
                }
                else
                {
                    Console.WriteLine("LDAP認証に失敗しました。");
                    // ログイン失敗イベントを実行
                    LoginFailureFunction?.Invoke();
                }
            });
        }

        // イベントハンドラのデリゲート
        public event EventHandler<EventArgs> LoginCompleted;
    }
}
