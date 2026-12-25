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
    public class CustomerGroupWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CustomerGroupWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<CustomerGroupViewModel> Select()
        {
            List<CustomerGroupViewModel> result = new List<CustomerGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "CustomerGroup/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CustomerGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(CustomerGroupViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CustomerGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CustomerGroup/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(CustomerGroupViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CustomerGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "CustomerGroup/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "CustomerGroup/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

    }
}
