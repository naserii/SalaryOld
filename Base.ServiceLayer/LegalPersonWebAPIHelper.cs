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
    public class LegalPersonWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public LegalPersonWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public LegalPersonViewModel SelectByID(string ID)
        {
            LegalPersonViewModel result = new LegalPersonViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "LegalPerson/GetByID/0?ID=" + ID).Result;
            result = JsonConvert.DeserializeObject<LegalPersonViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public LegalPersonViewModel SelectByIdentificationCode(string IdentificationCode)
        {
            LegalPersonViewModel result = new LegalPersonViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "LegalPerson/GetByIdentificationCode/0?IdentificationCode=" + IdentificationCode).Result;
            result = JsonConvert.DeserializeObject<LegalPersonViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckIdentificationCode(string IdentificationCode, string ID)
        {
            bool result = false;
            string parameters = "LegalPerson/CheckIdentificationCode/0?IdentificationCode=" + IdentificationCode + "&ID=" + ID;
            HttpResponseMessage response = this.client.GetAsync(this.url + parameters).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<LegalPersonViewModel> Select()
        {
            List<LegalPersonViewModel> result = new List<LegalPersonViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "LegalPerson/GetList").Result;
            result = JsonConvert.DeserializeObject<List<LegalPersonViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public LegalPersonViewModel Insert(LegalPersonViewModel entity, string userId)
        {
            LegalPersonViewModel result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<LegalPersonViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "LegalPerson/Create/0?userId=" + userId, content).Result;
            result = JsonConvert.DeserializeObject<LegalPersonViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public Response Update(LegalPersonViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<LegalPersonViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "LegalPerson/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "LegalPerson/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
