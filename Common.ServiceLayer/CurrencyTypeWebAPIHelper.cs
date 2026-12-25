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
    public class CurrencyTypeWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CurrencyTypeWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<CurrencyTypeViewModel> Select()
        {
            List<CurrencyTypeViewModel> result = new List<CurrencyTypeViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "CurrencyType/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CurrencyTypeViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(CurrencyTypeViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CurrencyTypeViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CurrencyType/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(CurrencyTypeViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CurrencyTypeViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CurrencyType/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "CurrencyType/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
