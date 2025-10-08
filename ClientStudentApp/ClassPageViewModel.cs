using Newtonsoft.Json;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace YourNamespace
{
    public class ClassPageViewModel : ReactiveObject
    {
        private ObservableCollection<Dictionary<string, object>> _classfileList;
        public ObservableCollection<Dictionary<string, object>> ClassfileList
        {
            get => _classfileList;
            set => this.RaiseAndSetIfChanged(ref _classfileList, value);
        }

        private Dictionary<string, object> _selectedClassfile;
        public Dictionary<string, object> SelectedClassfile
        {
            get => _selectedClassfile;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedClassfile, value);
                this.RaisePropertyChanged(nameof(SelectedClassfileName));
            }
        }

        public string SelectedClassfileName => SelectedClassfile != null && SelectedClassfile.ContainsKey("name")
            ? SelectedClassfile["name"].ToString()
            : string.Empty;

        public ReactiveCommand<Unit, Unit> SubmitDataCommand { get; }

        public ClassPageViewModel(string containername)
        {
            ClassfileList = new ObservableCollection<Dictionary<string, object>>();

            LectureData(containername);

            if (ClassfileList == null)
            {
                // �����f�[�^
                ClassfileList = new ObservableCollection<Dictionary<string, object>>
                {
                    new Dictionary<string, object> {{"name", "�\�t�g�E�F�A�H�w���K" }},
                    new Dictionary<string, object> { {"name", "�f�o�b�O�p�����l"}}
                };
            }

        }

        private void PrintClassFileList()
        {
            foreach (var container in ClassfileList)
            {
                Console.WriteLine("----- New Entry -----");
                foreach (var kvp in container)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }
        }

        public async Task LectureData(string containername)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var url = "http://(バックエンドAPI)/get_files";

                    var data = new { container_name = containername };
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = await response.Content.ReadAsStringAsync();
                        Console.WriteLine("Response from server: " + responseData);
                        
                        var receivedData = JsonConvert.DeserializeObject<List<string>>(responseData);

                        // ContainerList �̍X�V�܂��͒ǉ�
                        foreach (var filename in receivedData)
                        {
                            {
                                // �V�������ڂ�ǉ�
                                ClassfileList.Add(new Dictionary<string, object>
                                    {
                                        {"name", filename}
                                    });
                            }

                            // �R���\�[�����O�Ƀ��X�g�f�[�^���o��
                            PrintClassFileList();
                        }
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