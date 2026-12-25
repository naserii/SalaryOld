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
    public class NaturalPersonWorkHistoryWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public NaturalPersonWorkHistoryWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<NaturalPersonWorkHistoryViewModel> Select(int NaturalPersonID)
        {
            List<NaturalPersonWorkHistoryViewModel> result = new List<NaturalPersonWorkHistoryViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "NaturalPersonWorkHistory/GetList/0?NaturalPersonID=" + NaturalPersonID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<NaturalPersonWorkHistoryViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(NaturalPersonWorkHistoryViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<NaturalPersonWorkHistoryViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "NaturalPersonWorkHistory/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(NaturalPersonWorkHistoryViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<NaturalPersonWorkHistoryViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "NaturalPersonWorkHistory/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "NaturalPersonWorkHistory/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
