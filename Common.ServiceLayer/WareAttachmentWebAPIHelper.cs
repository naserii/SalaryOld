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
    public class WareAttachmentWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WareAttachmentWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public WareAttachmentViewModel Select(string ID)
        {
            WareAttachmentViewModel result = new WareAttachmentViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WareAttachment/Get/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<WareAttachmentViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<WareAttachmentViewModel> Select(int WareID)
        {
            List<WareAttachmentViewModel> result = new List<WareAttachmentViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WareAttachment/GetList/0?WareID=" + WareID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<WareAttachmentViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public Response Insert(WareAttachmentViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareAttachmentViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WareAttachment/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "WareAttachment/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
