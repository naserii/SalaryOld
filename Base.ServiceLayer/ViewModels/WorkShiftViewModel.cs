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
    public class WorkShiftViewModel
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
        
        
        [DisplayName("نوع شیفت")]
        [Display(Name = "نوع شیفت")]
        [Required(ErrorMessage = "نوع شیفت را انتخاب کنید")]
        public int ShiftType { get; set; }
        
        [DisplayName("عنوان شیفت")]
        [Display(Name = "عنوان شیفت")]
        [Required(ErrorMessage = "عنوان شیفت را وارد کنید")]
        public string Title { get; set; }



        [DisplayName("ساعت شروع")]
        [Display(Name = "ساعت شروع")]
        //[Required(ErrorMessage = "ساعت شروع را وارد کنید")]
        public DateTime StartDate2 { get; set; }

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
        public DateTime EndDate2 { get; set; }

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
