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
    public class DailyHourWorkWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public DailyHourWorkWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<DailyHourWorkViewModel> Select(int OrganizationCalenderID)
        {
            List<DailyHourWorkViewModel> result = new List<DailyHourWorkViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "DailyHourWork/GetList/0?OrganizationCalenderID=" + OrganizationCalenderID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<DailyHourWorkViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(DailyHourWorkViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<DailyHourWorkViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "DailyHourWork/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Update(DailyHourWorkViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<DailyHourWorkViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "DailyHourWork/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "DailyHourWork/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
