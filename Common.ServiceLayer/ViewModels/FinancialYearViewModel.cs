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
    public class FinancialYearViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "عنوان را وارد کنید")]
        public string FinancialYearTitle { get; set; }

        [DisplayName("شروع دوره")]
        [Display(Name = "شروع دوره")]
        [Required(ErrorMessage = "شروع دوره را وارد کنید")]
        public DateTime? StartDateFinancialPeriod { get; set; }
       
        [DisplayName("شروع دوره")]
        [Display(Name = "شروع دوره")]
        public string StartDateFinancialPeriodStr { get; set; }


        [DisplayName("پایان دوره")]
        [Display(Name = "پایان دوره")]
        [Required(ErrorMessage = "پایان دوره را وارد کنید")]
        public DateTime? EndDateFinancialPeriod { get; set; }

        [DisplayName("پایان دوره")]
        [Display(Name = "پایان دوره")]
        public string EndDateFinancialPeriodStr { get; set; }      
      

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
