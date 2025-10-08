using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.TestFlag
{
    public class FlagCheck
    {
        public async Task<(bool TestStatus, int TestTime)> FlagCheckAsync(string container)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {

                    var url = "https://(バックエンドAPI)/student/exam/status/" + container;

                    var data = new { container_name = container };
                    string jsonContent = JsonConvert.SerializeObject(data);

                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    string responseData = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Test Flag Status: " + responseData);

                    // JSON����X�e�[�^�X���p�[�X���āATrue/False�ɕϊ�
                    var result = JsonConvert.DeserializeObject<Dictionary<string, object>>(responseData);
                    bool teststatus = false;
                    int testtime = 0;

                    if (result != null && result.TryGetValue("status", out object statusValue))
                    {
                        // �T�[�o�[���� "True" �܂��� "False" ���Ԃ��Ă���Ɖ���
                        // statusValue �� bool �^�Ƃ��ĕԂ����ꍇ
                        if (statusValue is bool statusBool) // statusBool �������Œ�`
                        {
                            teststatus = statusBool; // ���̂܂ܒl����
                        }
                        else if (statusValue is string statusString) // ������Ƃ��Ă��Ή�
                        {
                            teststatus = statusString.Equals("True", StringComparison.OrdinalIgnoreCase);
                        }
                    }

                    //testtime �̎擾
                    if (result != null && result.TryGetValue("remaining_time", out object timeValue))
                    {
                        // object �^�̂܂܏���
                        if (timeValue is double doubleTime)
                        {
                            testtime = (int)doubleTime; // double����int�ɃL���X�g
                        }
                        else if (timeValue is long longTime) // long�^�̏ꍇ
                        {
                            testtime = (int)longTime; // long����int�ɃL���X�g
                        }
                        else if (timeValue is string strTime && int.TryParse(strTime, out int parsedTime))
                        {
                            testtime = parsedTime; // �������int�ɕϊ�
                        }
                    }
                    Console.WriteLine("teststatus:" + teststatus + "  testtime:" + testtime);
                    return (teststatus, testtime); // (status, remaining_time) �̃^�v����Ԃ�
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"TestFlagError: {ex.Message}");
                return (false, 0);
            }
        }
    }
}