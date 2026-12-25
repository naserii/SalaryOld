using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Base.ServiceLayer.ViewModels
{
    public class GridSettingsViewModel
    {
        public int ID { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string GridName { get; set; }
        public int UserID { get; set; }
        public string Settings { get; set; }
    }
}
