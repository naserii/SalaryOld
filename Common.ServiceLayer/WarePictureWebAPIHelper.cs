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
using Common.ServiceLayer.ViewModels;
using Messages;

namespace Common.ServiceLayer
{
    public class WarePictureWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WarePictureWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public WarePictureViewModel Select(string ID)
        {
            WarePictureViewModel result = new WarePictureViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WarePicture/Get/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<WarePictureViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }


        public List<WarePictureViewModel> Select(int WareID)
        {
            List<WarePictureViewModel> result = new List<WarePictureViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WarePicture/GetList/0?WareID=" + WareID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<WarePictureViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }


        public Response Insert(WarePictureViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WarePictureViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WarePicture/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }


      
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "WarePicture/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
