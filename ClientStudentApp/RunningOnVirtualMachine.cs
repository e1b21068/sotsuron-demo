using Serilog;
using System.Management;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.RunningOnVirtualMachine
{
    public class RunningOnVirtualMachine
    {
        public static async Task<bool> IsRunningOnVirtualMachine(string container)
        {
            var vmflag = await CheckVMSetting(container);

            if (vmflag = await CheckVMSetting(container))
            {
                return false;
            }

            try
            {
                Log.Warning("RunningOnVirtualMachine�̎��s");
                Console.WriteLine("RunningOnVirtualMachine�̎��s");
                using (var searcher = new ManagementObjectSearcher("SELECT Manufacturer, Model FROM Win32_ComputerSystem"))
                {
                    foreach (var item in searcher.Get())
                    {
                        string manufacturer = item["Manufacturer"].ToString().ToLower();
                        string model = item["Model"].ToString().ToLower();

                        // ���z�}�V���̃V�O�l�`��
                        string[] vmSignatures = { "vmware", "virtualbox", "kvm", "xen", "hyper-v", "qemu", "parallels" };

                        // �������܂��̓��f���ɉ��z�}�V���ɓ��L�̖��O���܂܂�Ă��邩�m�F
                        foreach (string signature in vmSignatures)
                        {
                            if (manufacturer.Contains(signature) || model.Contains(signature))
                            {
                                Log.Warning($"{signature}");
                                return true; // ���z�}�V����Ŏ��s��
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("�G���[���������܂���: " + ex.Message);
            }

            return false; // �����}�V����Ŏ��s��
        }

        public static async Task<bool> CheckVMSetting(string container)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {

                    var url = "https://(バックエンドAPI)/student/get_vm_block_setting";

                    var data = new { container_name = container };
                    string jsonContent = JsonConvert.SerializeObject(data);

                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    string responseData = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("VM Status: " + responseData);

                    // JSON����X�e�[�^�X���p�[�X���āATrue/False�ɕϊ�
                    var result = JsonConvert.DeserializeObject<Dictionary<string, object>>(responseData);
                    bool vmstatus = false;

                    if (result != null && result.TryGetValue("vmset", out object statusValue))
                    {
                        // �T�[�o�[���� "True" �܂��� "False" ���Ԃ��Ă���Ɖ���
                        // statusValue �� bool �^�Ƃ��ĕԂ����ꍇ
                        if (statusValue is bool statusBool) // statusBool �������Œ�`
                        {
                            vmstatus = statusBool; // ���̂܂ܒl����
                        }
                        else if (statusValue is string statusString) // ������Ƃ��Ă��Ή�
                        {
                            vmstatus = statusString.Equals("True", StringComparison.OrdinalIgnoreCase);
                        }
                    }

                    Console.WriteLine("vmstatus:" + vmstatus);
                    Log.Warning($"{vmstatus}");
                    return vmstatus;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CheckVMSettingError: {ex.Message}");
                return false;
            }
        }
    }
}