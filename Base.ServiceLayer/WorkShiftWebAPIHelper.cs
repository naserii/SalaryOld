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
using Newtonsoft.Json.Linq;

namespace Base.ServiceLayer
{
    public class WorkShiftWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WorkShiftWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<WorkShiftViewModel> Select()
        {
            List<WorkShiftViewModel> result = new List<WorkShiftViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WorkShift/GetList").Result;
            result = JsonConvert.DeserializeObject<List<WorkShiftViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public WorkShiftViewModel Select(int ID)
        {
            WorkShiftViewModel result = new WorkShiftViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WorkShift/GetByID/0?ID="+ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<WorkShiftViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        
        public Response Insert(WorkShiftViewModel entity, string userId)
        {
            Response result;
            
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WorkShiftViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WorkShift/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        
        public Response Update(WorkShiftViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WorkShiftViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WorkShift/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "WorkShift/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

    }
}
