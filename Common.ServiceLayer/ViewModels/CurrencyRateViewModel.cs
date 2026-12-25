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
    public class CurrencyRateViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        public virtual CurrencyTypeViewModel CurrencyType { get; set; }

        [DisplayName("نوع ارز")]
        [Display(Name = "نوع ارز")]
        [Required(ErrorMessage = "نوع ارز را وارد کنید")]
        public int CurrencyTypeID { get; set; }

        [DisplayName("تاریخ")]
        [Display(Name = "تاریخ")]
        [Required(ErrorMessage = "تاریخ را وارد کنید")]
        public DateTime? Date { get; set; }
        
        [DisplayName("تاریخ")]
        [Display(Name = "تاریخ")]
        public string DateStr { get; set; }

        [DisplayName("نرخ ارز")]
        [Display(Name = "نرخ ارز")]
        [Required(ErrorMessage = "نرخ ارز را وارد کنید")]
        public long Rate { get; set; }

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }
        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
