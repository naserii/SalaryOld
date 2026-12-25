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
    public class PersonAttachmentWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public PersonAttachmentWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public PersonAttachmentViewModel Select(string ID)
        {
            PersonAttachmentViewModel result = new PersonAttachmentViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "PersonAttachment/Get/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<PersonAttachmentViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<PersonAttachmentViewModel> Select(int LegalNaturalTypeID)
        {
            List<PersonAttachmentViewModel> result = new List<PersonAttachmentViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "PersonAttachment/GetList/0?LegalNaturalTypeID=" + LegalNaturalTypeID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<PersonAttachmentViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(PersonAttachmentViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<PersonAttachmentViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "PersonAttachment/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "PersonAttachment/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
