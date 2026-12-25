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
    public class ProviderWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public ProviderWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<ProviderViewModel> Select()
        {
            List<ProviderViewModel> result = new List<ProviderViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Provider/GetList").Result;
            result = JsonConvert.DeserializeObject<List<ProviderViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(ProviderViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<ProviderViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Provider/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(ProviderViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<ProviderViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Provider/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "Provider/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

    }
}
