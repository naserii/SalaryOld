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
    public class CompanyWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CompanyWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<CompanyViewModel> Select()
        {
            List<CompanyViewModel> result = new List<CompanyViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Company/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CompanyViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public CompanyViewModel Select(int ID)
        {
            CompanyViewModel result = new CompanyViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Company/GetByID/" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<CompanyViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public int SelectMaxID()
        {
            HttpResponseMessage response = this.client.GetAsync(this.url + "Company/GetMaxID").Result;
            int result = JsonConvert.DeserializeObject<int>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(CompanyViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CompanyViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Company/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Update(CompanyViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CompanyViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Company/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "Company/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }


    }
}
