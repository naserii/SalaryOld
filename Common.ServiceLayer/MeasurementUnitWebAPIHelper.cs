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
    public class MeasurementUnitWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public MeasurementUnitWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<MeasurementUnitViewModel> Select()
        {
            List<MeasurementUnitViewModel> result = new List<MeasurementUnitViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MeasurementUnit/GetList").Result;
            result = JsonConvert.DeserializeObject<List<MeasurementUnitViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(MeasurementUnitViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MeasurementUnitViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MeasurementUnit/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(MeasurementUnitViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MeasurementUnitViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MeasurementUnit/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "MeasurementUnit/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
