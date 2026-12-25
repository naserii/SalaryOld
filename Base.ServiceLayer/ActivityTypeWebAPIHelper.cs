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
    public class ActivityTypeWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public ActivityTypeWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<ActivityTypeViewModel> Select()
        {
            List<ActivityTypeViewModel> result = new List<ActivityTypeViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "ActivityType/GetList").Result;
            result = JsonConvert.DeserializeObject<List<ActivityTypeViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(ActivityTypeViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<ActivityTypeViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "ActivityType/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(ActivityTypeViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<ActivityTypeViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "ActivityType/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "ActivityType/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

    }
}
