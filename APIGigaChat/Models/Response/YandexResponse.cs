using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIGigaChat.Models.Response
{
    public class YandexResponse
    {
        public List<YandexOutput> output { get; set; }
    }

    public class YandexOutput
    {
        public List<YandexContent> content { get; set; }
    }

    public class YandexContent
    {
        public string text { get; set; }
        public string type { get; set; }
    }
}
