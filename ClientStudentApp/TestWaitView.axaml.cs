using Avalonia.Controls;
using MyApp.Proxy;
using MyApp.SetRegistry;
using MyApp.RunningOnVirtualMachine;
using System.Timers;
using MyApp.TestFlag;
using MyApp.LogRunningProcesses;
using Avalonia.Threading;
using Serilog;
using System;
using System.Collections.Generic;
using MyApp.Config;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using MyApp.Killcmd;

namespace YourNamespace
{
    public partial class TestWaitView : UserControl
    {
        private string containername = "";
        private string port = "";
        private string username = "";

        private Timer _flagtimer;
        private readonly FlagCheck _flagCheck = new FlagCheck();
        private bool moveflag = true;

        List<string> killprocess = new List<string>();

        public TestWaitView()
        {
            InitializeComponent();
        }

        public TestWaitView(string subject, string container, string port, string user)
        {
            InitializeComponent();
            username = user;
            this.port = port;
            SubjectName.Text = subject;
            containername = container;
            KillFile(containername);
            InitializeAsync();
        }

        private void OnNavigateToMainView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var mainWindow = (Window)this.VisualRoot;
            Proxy.UnSetProxy();
            mainWindow.Content = new StartView();
        }

        private async void InitializeAsync()
        {
            bool isRunningOnVM = await RunningOnVirtualMachine.IsRunningOnVirtualMachine(containername);
            if (isRunningOnVM)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    var mainWindow = (Window)this.VisualRoot;
                    mainWindow.Content = new VMCloseView();
                });
            }
            StartTimer();
        }

        private void StartTestView(int testTime)
        {
            Log.Warning($"{moveflag}");
            SetRegistry.CopilotSet();
            StopTimer();
            var mainWindow = (Window)this.VisualRoot;
            mainWindow.Content = new TestView(username, port, containername, testTime, killprocess);
        }

        //試験スタート待ち
        private void StartTimer()
        {
            // 5秒間隔で実行するように設定 (5000ミリ秒 = 5秒)
            _flagtimer = new Timer(5000);
            _flagtimer.Elapsed += async (sender, e) => SendStatus();
            _flagtimer.AutoReset = true; // 繰り返し実行
            _flagtimer.Enabled = true;   // タイマーを開始
        }
        private async void SendStatus()
        {
            LogRunningProcesses.LogProcesses();
            var (flagStatus, testTime) = await _flagCheck.FlagCheckAsync(containername);
            Console.WriteLine("var (flagStatus, testTime):" + flagStatus + testTime);
            if (flagStatus == true && moveflag == true)
            {
                moveflag = false;
                Dispatcher.UIThread.Post(() =>
                {
                    StartTestView(testTime);
                });
            }
            foreach (var file in killprocess)
            {
                Killcmd.KillBrowser(file);
            }
        }
        public void StopTimer()
        {
            _flagtimer?.Stop();
            _flagtimer?.Dispose();
        }
        // Viewが閉じられたときにタイマーを停止
        protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            StopTimer(); // タイマーを停止
        }

        //Killファイルプロセス取得
        private async Task KillFile(string containername)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var ip = Config.ipaddress();
                    var url = ip + "/read-file";

                    var data = new { save_directory = containername, filename = "killprocess.txt" };
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = await response.Content.ReadAsStringAsync();
                        Console.WriteLine("Killfileデータ: " + responseData);

                        // レスポンスをJSONとして解析し、file_contents配列を取得
                        using (JsonDocument document = JsonDocument.Parse(responseData))
                        {
                            JsonElement fileContentsElement;
                            if (document.RootElement.TryGetProperty("file_contents", out fileContentsElement) && fileContentsElement.ValueKind == JsonValueKind.Array)
                            {
                                // 配列をリストに変換
                                foreach (JsonElement item in fileContentsElement.EnumerateArray())
                                {
                                    killprocess.Add(item.GetString());
                                }

                                // 取得したリストを処理
                                foreach (var file in killprocess)
                                {
                                    Console.WriteLine($"killプロセス: {file}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("file_contentsが見つかりませんでした");
                            }
                        }

                    }
                    else
                    {
                        throw new Exception($"ファイルのダウンロードに失敗しました: {response.ReasonPhrase}");
                    }

                    Console.WriteLine($"終了");

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"KillError: {ex.Message}");
                }
            }
        }

    }
}