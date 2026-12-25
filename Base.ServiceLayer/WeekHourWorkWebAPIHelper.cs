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
    public class WeekHourWorkWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WeekHourWorkWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<WeekHourWorkViewModel> Select(int OrganizationCalenderID)
        {
            List<WeekHourWorkViewModel> result = new List<WeekHourWorkViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WeekHourWork/GetList/0?OrganizationCalenderID=" + OrganizationCalenderID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<WeekHourWorkViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(WeekHourWorkViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WeekHourWorkViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WeekHourWork/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

        public Response Update(WeekHourWorkViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WeekHourWorkViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WeekHourWork/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "WeekHourWork/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
