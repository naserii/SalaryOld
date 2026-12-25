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
    public class NaturalPersonWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public NaturalPersonWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public NaturalPersonViewModel SelectByID(string ID)
        {
            NaturalPersonViewModel result = new NaturalPersonViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "NaturalPerson/GetByID/0?ID=" + ID).Result;
            result = JsonConvert.DeserializeObject<NaturalPersonViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public NaturalPersonViewModel SelectByIdentificationCode(string IdentificationCode)
        {
            NaturalPersonViewModel result = new NaturalPersonViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "NaturalPerson/GetByIdentificationCode/0?IdentificationCode=" + IdentificationCode).Result;
            result = JsonConvert.DeserializeObject<NaturalPersonViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckIdentificationCode(string IdentificationCode, string ID)
        {
            bool result = false;
            string parameters = "NaturalPerson/CheckIdentificationCode/0?IdentificationCode=" + IdentificationCode + "&ID=" + ID;
            HttpResponseMessage response = this.client.GetAsync(this.url + parameters).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<NaturalPersonViewModel> SelectNonePersonnel()
        {
            List<NaturalPersonViewModel> result = new List<NaturalPersonViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "NaturalPerson/GetListNonePersonnel").Result;
            result = JsonConvert.DeserializeObject<List<NaturalPersonViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<NaturalPersonViewModel> SelectPersonnel()
        {
            List<NaturalPersonViewModel> result = new List<NaturalPersonViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "NaturalPerson/GetListPersonnel").Result;
            result = JsonConvert.DeserializeObject<List<NaturalPersonViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }


        public List<NaturalPersonViewModel> Select()
        {
            List<NaturalPersonViewModel> result = new List<NaturalPersonViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "NaturalPerson/GetList").Result;
            result = JsonConvert.DeserializeObject<List<NaturalPersonViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<NaturalPersonViewModel> SelectByOrganizationRoleID(int OrganizationRoleID)
        {
            List<NaturalPersonViewModel> result = new List<NaturalPersonViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "NaturalPerson/GetListByOrganizationRoleID/0?OrganizationRoleID=" + OrganizationRoleID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<NaturalPersonViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public NaturalPersonViewModel Insert(NaturalPersonViewModel entity, string userId)
        {
            NaturalPersonViewModel result = new NaturalPersonViewModel();

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<NaturalPersonViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "NaturalPerson/Create/0?userId=" + userId, content).Result;
            result = JsonConvert.DeserializeObject<NaturalPersonViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public Response Update(NaturalPersonViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<NaturalPersonViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "NaturalPerson/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "NaturalPerson/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
