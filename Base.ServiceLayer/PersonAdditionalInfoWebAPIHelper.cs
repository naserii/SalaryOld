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
    public class PersonAdditionalInfoWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public PersonAdditionalInfoWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<PersonAdditionalInfoViewModel> Select(int LegalNaturalTypeID)
        {
            List<PersonAdditionalInfoViewModel> result = new List<PersonAdditionalInfoViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "PersonAdditionalInfo/GetList/0?LegalNaturalTypeID=" + LegalNaturalTypeID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<PersonAdditionalInfoViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(PersonAdditionalInfoViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<PersonAdditionalInfoViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "PersonAdditionalInfo/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(PersonAdditionalInfoViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<PersonAdditionalInfoViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "PersonAdditionalInfo/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "PersonAdditionalInfo/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
