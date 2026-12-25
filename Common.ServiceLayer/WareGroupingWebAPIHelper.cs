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
    public class WareGroupingWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WareGroupingWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public bool IsMultiGroupingUsed()
        {
            HttpResponseMessage response = this.client.GetAsync(this.url + "WareGrouping/CheckIFMultiGroupingIsUsed").Result;
            var result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public WareGroupingViewModel Select(string ID)
        {
            WareGroupingViewModel result = new WareGroupingViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WareGrouping/Get/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<WareGroupingViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }


        public List<WareGroupingViewModel> Select(int WareID)
        {
            List<WareGroupingViewModel> result = new List<WareGroupingViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WareGrouping/GetList/0?WareID=" + WareID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<WareGroupingViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }


        public Response Insert(WareGroupingViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareGroupingViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WareGrouping/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

        public Response Update(WareGroupingViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareGroupingViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WareGrouping/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }


      
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "WareGrouping/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
