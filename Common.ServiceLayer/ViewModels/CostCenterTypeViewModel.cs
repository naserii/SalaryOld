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


namespace Common.ServiceLayer.ViewModels
{
    public class CostCenterTypeViewModel
    {
        public int ID { get; set; }

        public string Title { get; set; }
    }
}
