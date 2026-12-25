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
    public class OrganizationRoleWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public OrganizationRoleWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<OrganizationRoleViewModel> Select()
        {
            List<OrganizationRoleViewModel> result = new List<OrganizationRoleViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationRole/GetList").Result;
            result = JsonConvert.DeserializeObject<List<OrganizationRoleViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<OrganizationRoleViewModel2> Select2()
        {
            List<OrganizationRoleViewModel2> result = new List<OrganizationRoleViewModel2>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationRole/GetList").Result;
            result = JsonConvert.DeserializeObject<List<OrganizationRoleViewModel2>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<OrganizationRoleViewModel2> SelectByOrganizationChartID(int OrganizationChartID)
        {
            List<OrganizationRoleViewModel2> result = new List<OrganizationRoleViewModel2>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationRole/GetListByOrganizationChartID/0?OrganizationChartID=" + OrganizationChartID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<OrganizationRoleViewModel2>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public OrganizationRoleViewModel2 SelectByID(int ID)
        {
            OrganizationRoleViewModel2 result = new OrganizationRoleViewModel2();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationRole/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<OrganizationRoleViewModel2>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(OrganizationRoleViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationRoleViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationRole/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(OrganizationRoleViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationRoleViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationRole/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationRole/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
