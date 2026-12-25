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
    public class TaxTollRateWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public TaxTollRateWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<TaxTollRateViewModel> Select()
        {
            List<TaxTollRateViewModel> result = new List<TaxTollRateViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "TaxTollRate/GetList").Result;
            result = JsonConvert.DeserializeObject<List<TaxTollRateViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByFinancialYearIDForInsert(int FinancialYearID)
        {
            bool result;
            HttpResponseMessage response = this.client.GetAsync(this.url + "TaxTollRate/CheckByFinancialYearIDForInsert/0?FinancialYearID=" + FinancialYearID.ToString()).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByFinancialYearIDForUpdate(int ID, int FinancialYearID)
        {
            bool result;
            string parameters = "TaxTollRate/CheckByFinancialYearIDForUpdate/0?FinancialYearID=" + FinancialYearID.ToString() + "&ID=" + ID.ToString();
            HttpResponseMessage response = this.client.GetAsync(this.url + parameters).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(TaxTollRateViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<TaxTollRateViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "TaxTollRate/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(TaxTollRateViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<TaxTollRateViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "TaxTollRate/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "TaxTollRate/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
