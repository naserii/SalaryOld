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
    public class CostCenterWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CostCenterWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<CostCenterViewModel> Select()
        {
            List<CostCenterViewModel> result = new List<CostCenterViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "CostCenter/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CostCenterViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(CostCenterViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CostCenterViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CostCenter/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(CostCenterViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CostCenterViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CostCenter/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "CostCenter/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

    }
}
