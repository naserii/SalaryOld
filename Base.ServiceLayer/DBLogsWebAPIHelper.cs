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
    public class DBLogsWebAPIHelper
    {

        private string url = "";
        public HttpClient client = new HttpClient();

        public DBLogsWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<DBLogsViewModel> Select(string UserID, string TableName, string BeginDate, string EndDate, string RecordID)
        {
            List<DBLogsViewModel> result = new List<DBLogsViewModel>();
            string param = "UserID=" + UserID + "&TableName=" + TableName + "&BeginDate=" + BeginDate + "&EndDate=" + EndDate + "&RecordID=" + RecordID;
            HttpResponseMessage response = this.client.GetAsync(this.url + "DBLogs/GetList/0?" + param).Result;
            result = JsonConvert.DeserializeObject<List<DBLogsViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<DBLogsViewModel> GetTables()
        {
            List<DBLogsViewModel> result = new List<DBLogsViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "DBLogs/GetTables").Result;
            result = JsonConvert.DeserializeObject<List<DBLogsViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public DBLogsViewModel Select(long ID)
        {
            HttpResponseMessage response = this.client.GetAsync(this.url + "DBLogs/ShowData/" + ID.ToString()).Result;
            DBLogsViewModel result = JsonConvert.DeserializeObject<DBLogsViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }



    }
}
