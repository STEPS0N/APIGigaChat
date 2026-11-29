using APIGigaChat.Models;
using APIGigaChat.Models.Response;
using Newtonsoft.Json;
using System.Text;

namespace APIGigaChat
{
    internal class Program
    {
        static string ClientId = "01a22642-9ba8-7940-8e5a-367773ff3310";
        static string AuthorisationKey = "MDFhMjI2NDItOWJhOC03OTQwLThlNWEtMzY3NzczZmYzMzEwOjMyMzFkOTQ1LTc3N2UtNDY5NC1iNGE3LTA0YjgxODhlMTM5Zg==";
        static string IdCatalogYandex = "b1g1ch91m3l0v2qqbr2g";
        static string APIkeyYandex = "AQVN0bA65Y9lePAM7NnyVMML8tcAdN-LP5pbQstn";

        static async Task Main(string[] args)
        {
            //string Token = await GetToken(ClientId, AuthorisationKey);

            //if (Token == null)
            //{
            //    Console.WriteLine("Не удалось получить токен");
            //    return;
            //}

            List<string> history = new List<string>();

            while (true)
            {
                Console.Write("Вы: ");
                string Message = Console.ReadLine();

                history.Add("Пользователь: " + Message);

                //ResponseMessage Answer = await GetAnswer(Token, string.Join("\n", history));
                string answerYandex = await GetAnswerYandex(APIkeyYandex, IdCatalogYandex, string.Join("\n", history));

                //string reply = Answer.choices[0].message.content;
                //Console.WriteLine("GigaChat: " + reply);
                Console.WriteLine("YandexGPT: " + answerYandex);

                history.Add("Ассистент: " + answerYandex);
                //history.Add("Ассистент: " + reply);
            }
        }

        public static async Task<string> GetToken(string rqUID, string bearer)
        {
            string ReturnToken = null;
            string Url = "https://ngw.devices.sberbank.ru:9443/api/v2/oauth";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                    Request.Headers.Add("Accept", "application/json");
                    Request.Headers.Add("RqUID", rqUID);
                    Request.Headers.Add("Authorization", $"Bearer {bearer}");

                    var Data = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("scope", "GIGACHAT_API_PERS")
                    };

                    Request.Content = new FormUrlEncodedContent(Data);

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        string ResponseContent = await Response.Content.ReadAsStringAsync();
                        ResponseToken Token = JsonConvert.DeserializeObject<ResponseToken>(ResponseContent);
                        ReturnToken = Token.access_token;
                    }
                }
            }
            return ReturnToken;
        }

        public static async Task<ResponseMessage> GetAnswer(string token, string message)
        {
            ResponseMessage responseMessage = null;

            string Url = "https://gigachat.devices.sberbank.ru/api/v1/chat/completions";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                    Request.Headers.Add("Accept", "application/json");
                    Request.Headers.Add("Authorization", $"Bearer {token}");

                    Request DataRequest = new Request()
                    {
                        model = "GigaChat",
                        stream = false,
                        repetition_penalty = 1,
                        messages = new List<Request.Message>()
                        {
                            new Request.Message()
                            {
                                role = "user",
                                content = message
                            }
                        }
                    };

                    string JsonContent = JsonConvert.SerializeObject(DataRequest);

                    Request.Content = new StringContent(JsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        string ResponseContent = await Response.Content.ReadAsStringAsync();

                        responseMessage = JsonConvert.DeserializeObject<ResponseMessage>(ResponseContent);
                    }
                }
            }
            return responseMessage;
        }

        public static async Task<string> GetAnswerYandex(string apiKey, string folderId, string input)
        {
            YandexResponse yandexResponse = null;

            string Url = "https://ai.api.cloud.yandex.net/v1/responses";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                    Request.Headers.Add("Authorization", $"Api-Key {apiKey}");

                    var data = new
                    {
                        model = $"gpt://{folderId}/aliceai-llm",
                        temperature = 0.8,
                        max_output_tokens = 1500,
                        input = input
                    };

                    string JsonContent = JsonConvert.SerializeObject(data);

                    Request.Content = new StringContent(JsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        string ResponseContent = await Response.Content.ReadAsStringAsync();

                        yandexResponse = JsonConvert.DeserializeObject<YandexResponse>(ResponseContent);
                    }
                }
            }
            return yandexResponse?.output?[0]?.content?[0]?.text;
        }
    }
}
