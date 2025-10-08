using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using System.Threading.Tasks;
using System;
using System.IO;
using MyApp.Proxy;
using MyApp.SetRegistry;
using MyApp.Config;
using Serilog;
using System.Net.Http;

namespace ClientStudentApp
{
    public partial class App : Application
    {
        private static readonly string logFilePath = "logs/myapp.log";
        public override void Initialize()
        {
            // Serilog の設定
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File(logFilePath)
                .CreateLogger();

            AvaloniaXamlLoader.Load(this);

            Proxy.SaveProxy();

            // 異常動作時（例外発生時）のイベント登録
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            // アプリケーション終了時のイベント登録
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
            {
                desktopLifetime.Exit += OnAppExit;
            }
        }

        // 異常動作時の処理
        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            Console.WriteLine($"Unhandled exception occurred: {exception?.Message}");
            Log.Warning($"Unhandled exception occurred: {exception?.Message}");
            Proxy.UnSetProxy();
            SetRegistry.CopilotUnSet();
        }

        // アプリケーション終了時の処理
        private async void OnAppExit(object sender, ControlledApplicationLifetimeExitEventArgs e)
        {
            Console.WriteLine("Application is exiting");
            Proxy.UnSetProxy();
            SetRegistry.CopilotUnSet();

            // ロガーを閉じてファイルを開放
            Log.CloseAndFlush();

            // ログファイルのサーバ送信
            await UploadAndDeleteLog();
        }

        // ログファイルをサーバに送信し、成功時に削除するメソッド
        private static async Task UploadAndDeleteLog()
        {
            var ip = Config.ipaddress();
            var serverUrl = ip + "/upload_log";
            Console.WriteLine($"最後：{serverUrl}");
            try
            {
                using (HttpClient client = new HttpClient())
                using (var content = new MultipartFormDataContent())
                {
                    content.Add(new StreamContent(File.OpenRead(logFilePath)), "file", "myapp.log");

                    var response = await client.PostAsync(serverUrl, content);
                    response.EnsureSuccessStatusCode();

                    // 送信に成功した場合のみファイルを削除
                    File.Delete(logFilePath);
                    Console.WriteLine("ログファイルをサーバに送信し、削除しました。");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ログ送信エラー: {ex.Message}");
            }
        }

        public override void OnFrameworkInitializationCompleted()
        {
            // プラットフォーム情報を初期化
            PlatformInfo.Initialize();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Startup += (_, _) => Log.Information("Application starting");
                desktop.Exit += (_, _) => Log.Information("Application exiting");
                desktop.MainWindow = new MainWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}