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
    public class PieceWareViewModel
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
        
        [DisplayName("قطعه")]
        [Display(Name = "قطعه")]
        public int PieceWareID { get; set; }
        public virtual WareViewModel PWare { get; set; }
        
        [DisplayName("ضریب مصرف")]
        [Display(Name = "ضریب مصرف")]
        public float ConsumptionRate { get; set; }

        [DisplayName("فورمول ساخت")]
        [Display(Name = "فورمول ساخت")]
        public int Formul { get; set; }
        

        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
