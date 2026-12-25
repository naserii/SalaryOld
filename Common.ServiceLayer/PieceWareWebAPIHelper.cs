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
    public class PieceWareWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public PieceWareWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public PieceWareViewModel Select(string ID)
        {
            PieceWareViewModel result = new PieceWareViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "PieceWare/Get/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<PieceWareViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<PieceWareViewModel> Select(int WareID)
        {
            List<PieceWareViewModel> result = new List<PieceWareViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "PieceWare/GetList/0?WareID=" + WareID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<PieceWareViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public Response Insert(PieceWareViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<PieceWareViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "PieceWare/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Update(PieceWareViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<PieceWareViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "PieceWare/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "PieceWare/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
