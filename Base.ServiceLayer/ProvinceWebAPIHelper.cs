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
    public class ProvinceWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public ProvinceWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<ProvinceViewModel> Select()
        {
            List<ProvinceViewModel> result = new List<ProvinceViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Province/GetList").Result;
            result = JsonConvert.DeserializeObject<List<ProvinceViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(ProvinceViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<ProvinceViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Province/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(ProvinceViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<ProvinceViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Province/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "Province/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
