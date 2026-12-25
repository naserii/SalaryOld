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
    public class LegalNaturalTypeWebAPIHelper
    {
         private string url = "";
        public HttpClient client = new HttpClient();

        public LegalNaturalTypeWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<SaleAgentsViewModel> Select()
        {
            List<SaleAgentsViewModel> result = new List<SaleAgentsViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "LegalNaturalType/GetSelaAgents/0").Result;
            result = JsonConvert.DeserializeObject<List<SaleAgentsViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public LegalNaturalTypeViewModel SelectByNaturalPersonID(string NaturalPersonID)
        {
            LegalNaturalTypeViewModel result = new LegalNaturalTypeViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "LegalNaturalType/GetByNaturalPersonID/0?NaturalPersonID=" + NaturalPersonID).Result;
            result = JsonConvert.DeserializeObject<LegalNaturalTypeViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public LegalNaturalTypeViewModel SelectByLegalPersonID(string LegalPersonID)
        {
            LegalNaturalTypeViewModel result = new LegalNaturalTypeViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "LegalNaturalType/GetByLegalPersonID/0?LegalPersonID=" + LegalPersonID).Result;
            result = JsonConvert.DeserializeObject<LegalNaturalTypeViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
    }
}
