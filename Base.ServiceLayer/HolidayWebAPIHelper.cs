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
    public class HolidayWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public HolidayWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<HolidayViewModel> Select(int OrganizationCalenderID)
        {
            List<HolidayViewModel> result = new List<HolidayViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Holiday/GetList/0?OrganizationCalenderID=" + OrganizationCalenderID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<HolidayViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(HolidayViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<HolidayViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Holiday/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Update(HolidayViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<HolidayViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Holiday/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "Holiday/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
