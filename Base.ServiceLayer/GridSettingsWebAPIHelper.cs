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
    public class GridSettingsWebAPIHelper
    {
        
        private string url = "";
        public HttpClient client = new HttpClient();

        public GridSettingsWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }
        public string GetList(string Controller, string Action, string GridName)
        {
            string UserID = "-1";
            string urlParams = "Controller=" + Controller + "&Action=" + Action + "&GridName=" + GridName + "&UserID=" + UserID;
            HttpResponseMessage response = this.client.GetAsync(this.url + "GridSettings/GetList/0?" + urlParams).Result;
            return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Save(string Controller, string Action, string GridName, string Settings)
        {
            Response result;

            string UserID = "-1";
            string urlParams = "Controller=" + Controller + "&Action=" + Action + "&GridName=" + GridName + "&UserID=" + UserID + "&Settings=" + Settings;

            GridSettingsViewModel entity = new GridSettingsViewModel();
            entity.Controller = Controller;
            entity.Action = Action;
            entity.GridName = GridName;
            entity.Settings = Settings;
            entity.UserID = -1;
            entity.ID = -1;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();

            HttpContent content = new ObjectContent<GridSettingsViewModel>(entity, jsonFormatter);

            HttpResponseMessage response = client.PostAsync(this.url + "GridSettings/Save/",content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

    }
}
