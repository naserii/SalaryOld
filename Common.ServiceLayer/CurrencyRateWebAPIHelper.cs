using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Formatting;
using Common.ServiceLayer.ViewModels;
using Messages;

namespace Common.ServiceLayer
{
    public class CurrencyRateWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CurrencyRateWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<CurrencyRateViewModel> Select()
        {
            List<CurrencyRateViewModel> result = new List<CurrencyRateViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "CurrencyRate/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CurrencyRateViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(CurrencyRateViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CurrencyRateViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CurrencyRate/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(CurrencyRateViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CurrencyRateViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CurrencyRate/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "CurrencyRate/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
