using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Markdig;
using MyApp.Proxy;
using MyApp.SetRegistry;
using System.Diagnostics;
using System.IO;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Collections.Generic;


namespace YourNamespace
{
    public partial class ClassPageView : UserControl
    {
        private string selectfile = "";
        private string containername = "";
        private bool isRequestInProgress = false;

        public ClassPageView()
        {
            InitializeComponent();
            //MarkdownView();
        }

        public ClassPageView(string subject, string containername)
        {
            InitializeComponent();
            this.containername = containername;
            SubjectName.Text = subject;
            DataContext = new ClassPageViewModel(containername);
            //MarkdownView();
        }

        private void OnNavigateToClassworkView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            SetRegistry.CopilotUnSet();
            var mainWindow = (Window)this.VisualRoot;
            mainWindow.Content = new ClassworkView();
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

        private void OnFileOpenButtonClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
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
                SetRegistry.CopilotSet();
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
                    var url = "http://(バックエンドAPI)/download_file";

                    var data = new { save_directory = containername, filename = selectfile };
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    if (response.IsSuccessStatusCode)
                    {
                        var filePath = Path.Combine(containername, selectfile);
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
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }


        //Markdown�t�@�C���̉�ʕ\��
        public void MarkdownView(string filepath)
        {
            try
            {
                //string appDirectory = AppContext.BaseDirectory;
                //string markdownFilePath = Path.Combine(appDirectory, "../../../test.md");
                string markdownFilePath = Path.Combine(filepath);
                string markdownContent = File.ReadAllText(markdownFilePath, Encoding.UTF8);
                //string markdownContent = appDirectory;
                string htmlContent = Markdown.ToHtml(markdownContent);
                DisplayHtmlInBrowser(htmlContent);
                //��̓u���E�U�ŕ\���E���̓A�v���ŕ\��
                TextBlock markdownTextBlock = this.FindControl<TextBlock>("markdownTextBlock");
                markdownTextBlock.Text = markdownContent;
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

    }
}