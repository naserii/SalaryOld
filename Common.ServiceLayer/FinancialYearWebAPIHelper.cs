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
    public class FinancialYearWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public FinancialYearWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<FinancialYearViewModel> Select()
        {
            List<FinancialYearViewModel> result = new List<FinancialYearViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "FinancialYear/GetList").Result;
            result = JsonConvert.DeserializeObject<List<FinancialYearViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(FinancialYearViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<FinancialYearViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "FinancialYear/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(FinancialYearViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<FinancialYearViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "FinancialYear/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "FinancialYear/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
