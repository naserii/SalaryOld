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
    public class LogUserWebAPIHelper
    {

        private string url = "";
        public HttpClient client = new HttpClient();

        public LogUserWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<LogUserViewModel> Select(int UserID, string TableName, DateTime BeginDate, DateTime EndDate)
        {
            List<LogUserViewModel> result = new List<LogUserViewModel>();
            string param = "UserID=" + UserID.ToString() + "&TableName=" + TableName + "&BeginDate=" + BeginDate.ToString() + "&EndDate=" + EndDate.ToString();
            HttpResponseMessage response = this.client.GetAsync(this.url + "LogUser/GetList/0?" + param).Result;
            result = JsonConvert.DeserializeObject<List<LogUserViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
    }
}
