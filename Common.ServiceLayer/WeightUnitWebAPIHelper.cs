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
    public class WeightUnitWebAPIHelper
    {
         private string url = "";
        public HttpClient client = new HttpClient();

        public WeightUnitWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<WeightUnitViewModel> Select()
        {
            List<WeightUnitViewModel> result = new List<WeightUnitViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WeightUnit/GetList").Result;
            result = JsonConvert.DeserializeObject<List<WeightUnitViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(WeightUnitViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WeightUnitViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WeightUnit/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(WeightUnitViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WeightUnitViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WeightUnit/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "WeightUnit/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
