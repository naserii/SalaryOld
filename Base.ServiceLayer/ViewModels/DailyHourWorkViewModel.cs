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
    public class DailyHourWorkViewModel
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

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }

        public virtual OrganizationCalenderViewModel OrganizationCalender { get; set; }
      
        [DisplayName("تقویم سازمانی")]
        [Display(Name = "تقویم سازمانی")]
        [Required(ErrorMessage = "تقویم سازمانی را انتخاب کنید")]
        public int OrganizationCalenderID { get; set; }
      
        public virtual WorkShiftViewModel WorkShift { get; set; }
       
        [DisplayName("نوع شیفت")]
        [Display(Name = "نوع شیفت")]
        [Required(ErrorMessage = "نوع شیفت را انتخاب کنید")]
        public int WorkShiftID { get; set; }

        [DisplayName("روز")]
        [Display(Name = "روز")]
        public DateTime? Day { get; set; }

        [DisplayName("روز")]
        [Display(Name = "روز")]
        [Required(ErrorMessage = "روز را انتخاب کنید")]
        public string DayStr { get; set; }

        [DisplayName("ساعت شروع")]
        [Display(Name = "ساعت شروع")]
        //[Required(ErrorMessage = "ساعت شروع را وارد کنید")]
        public DateTime StartTime2 { get; set; }

        [DisplayName("دقیقه شروع")]
        [Display(Name = "دقیقه شروع")]
        [Required(ErrorMessage = "دقیقه شروع را وارد کنید")]
        public int StartTimeMin { get; set; }

        [DisplayName("ساعت شروع")]
        [Display(Name = "ساعت شروع")]
        [Required(ErrorMessage = "ساعت شروع را وارد کنید")]
        public int StartTimeHour { get; set; }

        [DisplayName("ساعت شروع")]
        [Display(Name = "ساعت شروع")]
        public string StartTime { get; set; }


        [DisplayName("ساعت پایان")]
        [Display(Name = "ساعت پایان")]
        //[Required(ErrorMessage = "ساعت پایان را وارد کنید")]
        public DateTime EndTime2 { get; set; }

        [DisplayName("دقیقه پایان")]
        [Display(Name = "دقیقه پایان")]
        [Required(ErrorMessage = "دقیقه پایان را وارد کنید")]
        public int EndTimeMin { get; set; }

        [DisplayName("ساعت پایان")]
        [Display(Name = "ساعت پایان")]
        [Required(ErrorMessage = "ساعت پایان را وارد کنید")]
        public int EndTimeHour { get; set; }

        [DisplayName("ساعت پایان")]
        [Display(Name = "ساعت پایان")]
        public string EndTime { get; set; }

    }
}
