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
    public class WeekHourWorkViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int UserID { get; set; }

        [ScaffoldColumn(false)]
        [Bindable(false)]
        public DateTime CreateDate { get; set; }
     
        public virtual WorkShiftViewModel WorkShift { get; set; }

        [DisplayName("نوع شیفت")]
        [Display(Name = "نوع شیفت")]
        [Required(ErrorMessage = "نوع شیفت را انتخاب کنید")]
        public int WorkShiftID { get; set; }

        public virtual OrganizationCalenderViewModel OrganizationCalender { get; set; }
        
        [DisplayName("تقویم سازمانی")]
        [Display(Name = "تقویم سازمانی")]
        [Required(ErrorMessage = "تقویم سازمانی را انتخاب کنید")]
        public int OrganizationCalenderID { get; set; }

        [DisplayName("روز")]
        [Display(Name = "روز")]
        [Required(ErrorMessage = "روز را انتخاب کنید")]
        public int WeekID { get; set; }

        [DisplayName("ساعت شروع")]
        [Display(Name = "ساعت شروع")]
        //[Required(ErrorMessage = "ساعت شروع را وارد کنید")]
        public DateTime? StartDate2 { get; set; }

        [DisplayName("دقیقه شروع")]
        [Display(Name = "دقیقه شروع")]
        [Required(ErrorMessage = "دقیقه شروع را وارد کنید")]
        public int StartDateMin { get; set; }

        [DisplayName("ساعت شروع")]
        [Display(Name = "ساعت شروع")]
        [Required(ErrorMessage = "ساعت شروع را وارد کنید")]
        public int StartDateHour { get; set; }

        [DisplayName("ساعت شروع")]
        [Display(Name = "ساعت شروع")]
        public string StartDate { get; set; }





        [DisplayName("ساعت پایان")]
        [Display(Name = "ساعت پایان")]
        //[Required(ErrorMessage = "ساعت پایان را وارد کنید")]
        public DateTime? EndDate2 { get; set; }

        [DisplayName("دقیقه پایان")]
        [Display(Name = "دقیقه پایان")]
        [Required(ErrorMessage = "دقیقه پایان را وارد کنید")]
        public int EndDateMin { get; set; }

        [DisplayName("ساعت پایان")]
        [Display(Name = "ساعت پایان")]
        [Required(ErrorMessage = "ساعت پایان را وارد کنید")]
        public int EndDateHour { get; set; }

        [DisplayName("ساعت پایان")]
        [Display(Name = "ساعت پایان")]
        public string EndDate { get; set; }

       
    }
}
