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
    public class TaxTollRateViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("سال مالی")]
        [Display(Name = "سال مالی")]
        [Required(ErrorMessage = "سال مالی را وارد کنید")]     
        public int FinancialYearID { get; set; }
        //public virtual FinancialYearViewModel FinancialYear { get; set; }

        [DisplayName("نرخ مالیات")]
        [Display(Name = "نرخ مالیات")]
        [Required(ErrorMessage = "نرخ مالیات را وارد کنید")]   
        public int TaxRate { get; set; }
      
        [DisplayName("نرخ عوارض")]
        [Display(Name = "نرخ عوارض")]
        [Required(ErrorMessage = "نرخ عوارض را وارد کنید")]   
        public int TollRate { get; set; }

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }

        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int UserID { get; set; }

        [DisplayName("تاریخ ثبت")]
        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; }
    }
}
