using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using MyApp.Proxy;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using System.Text;
using Markdig;
using System.Diagnostics;
using System.Timers;
using MyApp.SetCurl;
using MyApp.TestFlag;
using Serilog;
using MyApp.Config;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text.Json;
using MyApp.Killcmd;
using MyApp.LogRunningProcesses;

namespace YourNamespace
{
    public partial class TestView : UserControl
    {
        private string username = "";
        private string port = "";
        private string containername = "";
        private bool isRequestInProgress = false;

        private DispatcherTimer _timer;
        private TimeSpan _remainingTime;
        private DateTime _endTime;

        private Timer _curltimer;
        private readonly StatusNotifier _curl;
        private readonly FlagCheck _flagcheck;

        List<string> killprocess = new List<string>();

        public TestView()
        {
            InitializeComponent();
        }

        public TestView(string username, string port, string container, int testtime, List<string> Killprocess)
        {
            InitializeComponent();

            this.username = username;
            this.port = port;
            this.containername = container;
            this.killprocess = Killprocess;
            
            _curl = new StatusNotifier();
            _flagcheck = new FlagCheck();
            StartTimer();
            // カウントダウンの時間を設定（例：秒単位）
            _remainingTime = TimeSpan.FromSeconds(testtime);
            _endTime = DateTime.Now.Add(_remainingTime);
            // DispatcherTimerの設定
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += OnTimerTick;
            _timer.Start();
            FileOpen();
        }

        //画面移動(Closeへ)
        private void EndCloseView()
        {
            StopTimer();
            var mainWindow = (Window)this.VisualRoot;
            mainWindow.Content = new CloseView();
        }

        //試験時間のタイマー表示
        private void OnTimerTick(object sender, EventArgs e)
        {
            _remainingTime = _endTime - DateTime.Now;

            if (_remainingTime.TotalSeconds <= 0)
            {
                // タイマー終了時の処理
                _timer.Stop();
                TimerText.Text = "Time's up!";
            }
            else
            {
                // カウントダウンタイマーの更新
                TimerText.Text = _remainingTime.ToString(@"hh\:mm\:ss");
            }
        }

        //アプリケーションの監視処理
        // タイマーをスタートさせるメソッド
        private void StartTimer()
        {
            // 5秒間隔で実行するように設定 (5000ミリ秒 = 5秒)
            _curltimer = new Timer(5000);
            _curltimer.Elapsed += async (sender, e) => await SendStatus();
            _curltimer.AutoReset = true; // 繰り返し実行
            _curltimer.Enabled = true;   // タイマーを開始
        }
        // サーバに状態を通知するメソッド
        private async Task SendStatus()
        {
            LogRunningProcesses.LogProcesses();
            await _curl.NotifyStatusAsync(username, port); // サーバに通知
            var (flagStatus, testTime) = await _flagcheck.FlagCheckAsync(containername);
            if (!flagStatus)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    EndCloseView();
                });
            }
            foreach (var file in killprocess)
            {
                Killcmd.KillBrowser(file);
            }
        }
        // タイマーを停止するメソッド
        public void StopTimer()
        {
            Killcmd.KillBrowser("chrome");
            Killcmd.KillBrowser("msedge");
            _curltimer?.Stop();
            _curltimer?.Dispose();
        }

        // Viewが閉じられたときにタイマーを停止
        protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            StopTimer(); // タイマーを停止
        }

        private async Task FileOpen()
        {

            // 既にリクエストが進行中の場合は、何もしない
            if (isRequestInProgress)
            {
                return;
            }

            // リクエストの進行中を設定
            isRequestInProgress = true;

            try
            {
                // FastAPIサーバーにアクセス
                FilePath();
                Console.WriteLine($"アクセス成功");
            }
            finally
            {
                // 処理が完了したらフラグをリセット
                isRequestInProgress = false;
            }

        }

        //ファイルパス取得
        private async Task FilePath()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var ip = Config.ipaddress();
                    var url = ip + "/download_file";

                    var data = new { save_directory = containername, filename = "test.md" };
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();
                    if (response.IsSuccessStatusCode)
                    {
                        var filePath = Path.Combine(containername, "test.md");
                        var directoryPath = Path.GetDirectoryName(filePath);
                        try
                        {
                            if (!Directory.Exists(directoryPath))
                            {
                                Directory.CreateDirectory(directoryPath);
                            }
                            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                            {
                                await response.Content.CopyToAsync(fileStream);
                            }

                            Console.WriteLine($"File saved to: {filePath}");
                            MarkdownView(filePath);
                        }
                        finally
                        {
                            // プログラムの動作終了時にディレクトリと内部のファイルを削除
                            if (Directory.Exists(directoryPath))
                            {
                                Directory.Delete(directoryPath, true);
                                // trueにするとディレクトリ内部のファイルやサブディレクトリも削除されます
                            }
                        }
                    }
                    else
                    {
                        Log.Warning($"ファイルのダウンロードに失敗しました: {response.ReasonPhrase}");
                        throw new Exception($"ファイルのダウンロードに失敗しました: {response.ReasonPhrase}");
                    }

                    Console.WriteLine($"終了");

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"パスError: {ex.Message}");
                    Log.Warning($"パスError: {ex.Message}");
                }
            }
        }

        //Markdownファイルの画面表示
        public void MarkdownView(string filepath)
        {
            try
            {
                string markdownFilePath = Path.Combine(filepath);
                string markdownContent = File.ReadAllText(markdownFilePath, Encoding.UTF8);
                string htmlContent = Markdown.ToHtml(markdownContent);
                //ブラウザで表示
                DisplayHtmlInBrowser(htmlContent);
            }
            catch (FileNotFoundException ex)
            {
                // ファイルが見つからない場合のエラーメッセージを表示
                Log.Warning($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                // 他のエラーの場合のエラーメッセージを表示
                Log.Warning($"Unexpected Error: {ex.Message}");
            }
        }

        public void DisplayHtmlInBrowser(string htmlContent)
        {
            string tempFilePath = Path.GetTempFileName() + ".html";
            File.WriteAllText(tempFilePath, htmlContent);
            Process.Start(new ProcessStartInfo
            {
                FileName = tempFilePath,
                UseShellExecute = true,
                Verb = "open"
            });
        }

    }
}
