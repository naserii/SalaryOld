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
    public class SubGroupWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public SubGroupWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<SubGroupViewModel> Select()
        {
            List<SubGroupViewModel> result = new List<SubGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "SubGroup/GetList").Result;
            result = JsonConvert.DeserializeObject<List<SubGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public SubGroupViewModel SelectByID(int ID)
        {
            SubGroupViewModel result = new SubGroupViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "SubGroup/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<SubGroupViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(SubGroupViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<SubGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "SubGroup/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(SubGroupViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<SubGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "SubGroup/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "SubGroup/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
