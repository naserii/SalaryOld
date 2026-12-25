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
    public class WareGroupingViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }
       
        [DisplayName("کالا")]
        [Display(Name = "کالا")]
        public int WareID { get; set; }
        public virtual WareViewModel Ware { get; set; }

        [DisplayName("گروه")]
        [Display(Name = "گروه")]
        public int SubGroupID { get; set; }
        public virtual SubGroupViewModel SubGroup { get; set; }
      
        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }
    
    }
}
