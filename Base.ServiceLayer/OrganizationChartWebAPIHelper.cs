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
    public class OrganizationChartWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public OrganizationChartWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<OrganizationChartViewModel> Select()
        {
            List<OrganizationChartViewModel> result = new List<OrganizationChartViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationChart/GetList").Result;
            result = JsonConvert.DeserializeObject<List<OrganizationChartViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public OrganizationChartViewModel SelectByID(int ID)
        {
            OrganizationChartViewModel result = new OrganizationChartViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationChart/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<OrganizationChartViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(OrganizationChartViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationChartViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationChart/Create/0?userId=" + userId, content).Result;

            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(OrganizationChartViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationChartViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationChart/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationChart/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

    }
}
