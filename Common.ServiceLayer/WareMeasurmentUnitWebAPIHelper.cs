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
    public class WareMeasurmentUnitWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WareMeasurmentUnitWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }


        public List<WareMeasurmentUnitViewModel> Select(int? ID)
        {
            List<WareMeasurmentUnitViewModel> result = new List<WareMeasurmentUnitViewModel>();

            string url2 = this.url + "WareMeasurmentUnit/GetList/0?WareID";
            if(ID != null)
                url2 = this.url + "WareMeasurmentUnit/GetList/0?WareID=" + ID.ToString();
            
            HttpResponseMessage response = this.client.GetAsync(url2).Result;
            result = JsonConvert.DeserializeObject<List<WareMeasurmentUnitViewModel>>(response.Content.ReadAsStringAsync().Result);

            List<WareMeasurmentUnitViewModel> resultFinal = new List<WareMeasurmentUnitViewModel>();

            resultFinal = result.Select(q => new WareMeasurmentUnitViewModel
            {
                AcceptationRange = q.AcceptationRange,
                CreateDate = q.CreateDate,
                ID = q.ID,
                RatioMeasurementUnit = q.RatioMeasurementUnit,
                SubMeasurementUnit = q.SubMeasurementUnit,
                SubMeasurementUnitID = q.SubMeasurementUnitID,
                Title = q.SubMeasurementUnit.Title,
                UserID = q.UserID,
                Ware = q.Ware,
                WareID = q.WareID
            }).ToList();

            return resultFinal;
        }

        public Response Insert(WareMeasurmentUnitViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareMeasurmentUnitViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WareMeasurmentUnit/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Update(WareMeasurmentUnitViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareMeasurmentUnitViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WareMeasurmentUnit/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "WareMeasurmentUnit/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
    }
}
