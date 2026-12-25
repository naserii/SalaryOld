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
    public class OrganizationPositionWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public OrganizationPositionWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<OrganizationPositionViewModel> Select(int NaturalPersonID)
        {
            List<OrganizationPositionViewModel> result = new List<OrganizationPositionViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "OrganizationPosition/GetList/0?NaturalPersonID=" + NaturalPersonID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<OrganizationPositionViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(OrganizationPositionViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationPositionViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationPosition/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(OrganizationPositionViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<OrganizationPositionViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationPosition/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "OrganizationPosition/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
