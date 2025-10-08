using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Styling;
using Avalonia.Threading;
using Newtonsoft.Json;
using ReactiveUI;

namespace YourNamespace
{
    public class ListTestViewModel : ReactiveObject
    {
        private List<Dictionary<string, object>> _containerList;
        public List<Dictionary<string, object>> ContainerList
        {
            get => _containerList;
            set => this.RaiseAndSetIfChanged(ref _containerList, value);
        }

        private Dictionary<string, object> _selectedContainer;
        public Dictionary<string, object> SelectedContainer
        {
            get => _selectedContainer;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedContainer, value);
                this.RaisePropertyChanged(nameof(SelectedContainerJpName));
            }
        }

        public string SelectedContainerName => SelectedContainer != null && SelectedContainer.ContainsKey("name")
            ? SelectedContainer["name"].ToString()
            : string.Empty;

        public string SelectedContainerJpName
        {
            get
            {
                if (SelectedContainer != null && SelectedContainer.ContainsKey("JpName"))
                {
                    return SelectedContainer["JpName"].ToString();
                }
                return string.Empty;
            }
        }

        public ReactiveCommand<Unit, Unit> SubmitDataCommand { get; }

        public ListTestViewModel()
        {
            // �����f�[�^
            ContainerList = new List<Dictionary<string, object>>
            {
                new Dictionary<string, object> { {"ID", "1"}, {"Status", "running" }, {"Ports", 11111 }, {"Type", "test"}, {"name", "Item 1"}, {"JpName", "�A�C�e��1"} },
                new Dictionary<string, object> { {"ID", "2"}, {"Status", "running" }, {"Ports", 22222 }, {"Type", "test"}, {"name", "Item 2"}, {"JpName", "�A�C�e��2"} },
            };

            // SubmitDataCommand�̏�����
            SubmitDataCommand = ReactiveCommand.CreateFromTask(SubmitData, outputScheduler: RxApp.MainThreadScheduler);

            // �ŏ��̃A�C�e����I��
            if (ContainerList.Count > 0)
            {
                SelectedContainer = ContainerList[0];
            }

            // �R���X�g���N�^�� SubmitDataCommand �����s
            // �R�}���h�̏�����
            //SubmitDataCommand = ReactiveCommand.CreateFromTask(async () =>
            //{
            //    await SubmitData();
            //});
            //SubmitDataCommand.Execute().Subscribe();
            // �R�}���h�̏������� UI �X���b�h�ōs����悤�ɂ���
            //Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            //{
            //    SubmitDataCommand.Execute().Subscribe();
            //});
        }

        public async Task SubmitData()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var url = "http://(バックエンドAPI)/get_containers";

                    var data = new { label = "test" };
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = await response.Content.ReadAsStringAsync();
                        Console.WriteLine("Response from server: " + responseData);
                        ContainerList = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(responseData);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}

//dotnet run > output.log ����Ŏ��s�����O���m�F����B