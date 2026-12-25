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
    public class OrganizationCalenderWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public OrganizationCalenderWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<OrganizationCalenderViewModel> Select()
        {
            List<OrganizationCalenderViewModel> result = new List<OrganizationCalenderViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationCalender/GetList").Result;
            result = JsonConvert.DeserializeObject<List<OrganizationCalenderViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public OrganizationCalenderViewModel Select(int ID)
        {
            OrganizationCalenderViewModel result = new OrganizationCalenderViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationCalender/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<OrganizationCalenderViewModel>(response.Content.ReadAsStringAsync().Result);

            int jy, jm, jd;
            Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(result.FromDate), out jy, out jm, out jd);
            result.FromDate = Convert.ToDateTime(jy.ToString() + "-" + jm.ToString() + "-" + jd.ToString());
            result.FromDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(result.ToDate), out jy, out jm, out jd);
            result.ToDate = Convert.ToDateTime(jy.ToString() + "-" + jm.ToString() + "-" + jd.ToString());
            result.ToDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            return result;
        }

        public OrganizationCalenderViewModel SelectWithoutChangeDate(int ID)
        {
            OrganizationCalenderViewModel result = new OrganizationCalenderViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationCalender/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<OrganizationCalenderViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(OrganizationCalenderViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationCalenderViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationCalender/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Copy(int OrganizationCalenderID, int OrganizationChartID, string Title, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = null;
            string Parameters = "&OrganizationCalenderID=" + OrganizationCalenderID.ToString();
            Parameters += "&OrganizationChartID=" + OrganizationChartID.ToString();
            Parameters += "&Title=" + Title.ToString();
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationCalender/Copy/0?userId=" + userId + Parameters, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Update(OrganizationCalenderViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationCalenderViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationCalender/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationCalender/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
