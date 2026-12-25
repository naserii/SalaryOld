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
using Base.ServiceLayer.ViewModels;
using Messages;

namespace Base.ServiceLayer
{
    public class CountryWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CountryWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<CountryViewModel> Select()
        {
            List<CountryViewModel> result = new List<CountryViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Country/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CountryViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(CountryViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CountryViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Country/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(CountryViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CountryViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Country/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "Country/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
