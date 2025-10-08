using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Markdig;
using MyApp.Proxy;
using MyApp.SetCurl;
using MyApp.SetRegistry;
using MyApp.Config;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace YourNamespace
{
    public partial class ClassworkView : UserControl
    {

        //private string selectsubject = "";
        private string selectcontainer = "";
        private string port = "";
        private string selectfile = "lecture.md";
        private bool isRequestInProgress = false;
        private Timer _timer;
        private readonly StatusNotifier _curl;

        public ClassworkView()
        {
            InitializeComponent();

            _curl = new StatusNotifier();
            DataContext = new ClassworkViewModel();

            // ViewModel�̐ݒ�
            var viewModel = (ClassworkViewModel)DataContext;
            viewModel.OnSelectedContainerChanged += HandleSelectedContainerChanged;
            
        }

        private void OnNavigateToMainView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Proxy.UnSetProxy();
            //SetRegistry.CopilotUnSet();
            var mainWindow = (Window)this.VisualRoot;
            mainWindow.Content = new HomeView();
        }

        private void HandleSelectedContainerChanged(object sender, EventArgs e)
        {
            // �����Ɋ֐��̎���������
            var SubjectData = this.DataContext as ClassworkViewModel;

            if (SubjectData != null)
            {
                selectcontainer = SubjectData.SelectedContainerName;
                port = SubjectData.SelectedContainerPorts;
            }

            Console.WriteLine("�R���e�i��: " + selectcontainer);
            Console.WriteLine("�|�[�g�ԍ�: " + port);

            Proxy.SetProxy(port);
            SetRegistry.CopilotSet();
            //LectureData();
            FileOpen();
            StartTimer();
        }

        private void OnNavigateToClassPageView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var SubjectData = this.DataContext as ClassworkViewModel;

            if (SubjectData != null)
            {
                //selectsubject = SubjectData.SelectedContainerJpName;
                selectcontainer = SubjectData.SelectedContainerName;
                port = SubjectData.SelectedContainerPorts;
            }

            //Console.WriteLine("�I�����X�g�̕ۑ��f�[�^: " + selectsubject);
            Console.WriteLine("�R���e�i��: " + selectcontainer);
            Console.WriteLine("�|�[�g�ԍ�: " + port);

            //var mainWindow = (Window)this.VisualRoot;
            //mainWindow.Content = new ClassPageView(selectsubject, selectcontainer);

            //Proxy.SetProxy(port);
            //LectureData();
            FileOpen();
        }

        private void OnCheckProxyButtonClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            string proxyServer = Proxy.CheckRegistryProxyServerSettings();
            string proxyEnable = Proxy.CheckRegistryProxyEnableSettings();

            if (!string.IsNullOrEmpty(proxyEnable) && proxyEnable != "0")
            {
                proxyenabletext.Text = $"proxyEnable: {proxyEnable}";
                proxyservertext.Text = $"Proxy is enabled: {proxyServer}";
            }
            else
            {
                proxyenabletext.Text = $"{proxyEnable}";
                proxyservertext.Text = "Proxy not";
            }
        }

        public async Task LectureData()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var ip = Config.ipaddress();


                    var url = ip + "/get_files";

                    var data = new { container_name = selectcontainer };
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = await response.Content.ReadAsStringAsync();
                        Console.WriteLine("Response from server: " + responseData);

                        var receivedData = JsonConvert.DeserializeObject<List<string>>(responseData);

                        foreach (var filename in receivedData)
                        {
                            {
                                selectfile = filename;
                            }
                        }
                    }

                    FileOpen();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private async Task FileOpen()
        {
            var FileSelect = this.DataContext as ClassPageViewModel;

            if (FileSelect != null)
            {
                selectfile = FileSelect.SelectedClassfileName;
            }

            // ���Ƀ��N�G�X�g���i�s���̏ꍇ�́A�������Ȃ�
            if (isRequestInProgress)
            {
                return;
            }

            // ���N�G�X�g�̐i�s����ݒ�
            isRequestInProgress = true;

            try
            {
                // FastAPI�T�[�o�[�ɃA�N�Z�X
                FilePath();
                Console.WriteLine($"�A�N�Z�X����");
            }
            finally
            {
                // ����������������t���O�����Z�b�g
                isRequestInProgress = false;
            }

        }


        //�t�@�C���p�X�擾
        private async Task FilePath()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    //var url = "http://(バックエンドAPI)/download_file";

                    var ip = Config.ipaddress();
                    var url = ip + "/download_file";

                    var data = new { save_directory = selectcontainer, filename = selectfile };
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    if (response.IsSuccessStatusCode)
                    {
                        var filePath = Path.Combine(selectcontainer, selectfile);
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
                            // �v���O�����̓���I�����Ƀf�B���N�g���Ɠ����̃t�@�C�����폜
                            if (Directory.Exists(directoryPath))
                            {
                                Directory.Delete(directoryPath, true);
                                // true�ɂ���ƃf�B���N�g�������̃t�@�C����T�u�f�B���N�g�����폜����܂�
                            }
                        }
                    }
                    else
                    {
                        throw new Exception($"�t�@�C���̃_�E�����[�h�Ɏ��s���܂���: {response.ReasonPhrase}");
                    }

                    Console.WriteLine($"�I��");

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"�p�XError: {ex.Message}");
                }
            }
        }

        //Markdown�t�@�C���̉�ʕ\��
        public void MarkdownView(string filepath)
        {
            try
            {
                string markdownFilePath = Path.Combine(filepath);
                string markdownContent = File.ReadAllText(markdownFilePath, Encoding.UTF8);
                string htmlContent = Markdown.ToHtml(markdownContent);
                DisplayHtmlInBrowser(htmlContent);
                //��̓u���E�U�ŕ\��
            }
            catch (FileNotFoundException ex)
            {
                // �t�@�C����������Ȃ��ꍇ�̃G���[���b�Z�[�W��\��
                TextBlock markdownTextBlock = this.FindControl<TextBlock>("markdownTextBlock");
                markdownTextBlock.Text = $"Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                // ���̃G���[�̏ꍇ�̃G���[���b�Z�[�W��\��
                TextBlock markdownTextBlock = this.FindControl<TextBlock>("markdownTextBlock");
                markdownTextBlock.Text = $"Unexpected Error: {ex.Message}";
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

        // �^�C�}�[���X�^�[�g�����郁�\�b�h
        private void StartTimer()
        {
            // 5�b�Ԋu�Ŏ��s����悤�ɐݒ� (5000�~���b = 5�b)
            _timer = new Timer(5000);
            _timer.Elapsed += async (sender, e) => await SendStatus();
            _timer.AutoReset = true; // �J��Ԃ����s
            _timer.Enabled = true;   // �^�C�}�[���J�n
        }
        // �T�[�o�ɏ�Ԃ�ʒm���郁�\�b�h
        private async Task SendStatus()
        {
            string user = "(管理ユーザID)";  // ���[�U��
            await _curl.NotifyStatusAsync(user, port); // �T�[�o�ɒʒm
        }
        // �^�C�}�[���~���郁�\�b�h
        public void StopTimer()
        {
            _timer?.Stop();
            _timer?.Dispose();
        }

        // View������ꂽ�Ƃ��Ƀ^�C�}�[���~
        protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            StopTimer(); // �^�C�}�[���~
        }
    }
}