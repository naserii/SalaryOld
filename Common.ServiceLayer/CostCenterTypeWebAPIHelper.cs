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
    public class CostCenterTypeWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CostCenterTypeWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<CostCenterTypeViewModel> Select()
        {
            List<CostCenterTypeViewModel> result = new List<CostCenterTypeViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "CostCenterType/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CostCenterTypeViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
    }
}
