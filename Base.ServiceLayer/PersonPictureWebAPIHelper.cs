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
    public class PersonPictureWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public PersonPictureWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public PersonPictureViewModel Select(string ID)
        {
            PersonPictureViewModel result = new PersonPictureViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "PersonPicture/Get/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<PersonPictureViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<PersonPictureViewModel> Select(int NaturalPersonID)
        {
            List<PersonPictureViewModel> result = new List<PersonPictureViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "PersonPicture/GetList/0?NaturalPersonID=" + NaturalPersonID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<PersonPictureViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(PersonPictureViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<PersonPictureViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "PersonPicture/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "PersonPicture/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
