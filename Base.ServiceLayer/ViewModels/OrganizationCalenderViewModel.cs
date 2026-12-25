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
    public class OrganizationCalenderViewModel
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

        [DisplayName("سال")]
        [Display(Name = "سال")]
        [Required(ErrorMessage = "سال را انتخاب کنید")]
        [Range(1300, 1500, ErrorMessage = "سال باید بین 1300 و 1500 باشد")]
        public int Year { get; set; }
        
        public virtual OrganizationChartViewModel OrganizationChart { get; set; }
        [DisplayName("واحد سازمانی")]
        [Display(Name = "واحد سازمانی")]
        [Required(ErrorMessage = "واحد سازمانی را انتخاب کنید")]
        public int OrganizationChartID { get; set; }

        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "عنوان را انتخاب کنید")]
        public string Title { get; set; }

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }

        [DisplayName("تاریخ شروع")]
        [Display(Name = "تاریخ شروع")]
        public DateTime? FromDate { get; set; }

        [DisplayName("تاریخ شروع")]
        [Display(Name = "تاریخ شروع")]
        public string FromDateStr { get; set; }

        [DisplayName("تاریخ پایان")]
        [Display(Name = "تاریخ پایان")]
        public DateTime? ToDate { get; set; }


        [DisplayName("تاریخ پایان")]
        [Display(Name = "تاریخ پایان")]
        public string ToDateStr { get; set; }


        public virtual ICollection<WeekHourWorkViewModel> WeekHourWorks { get; set; }
        public virtual ICollection<DailyHourWorkViewModel> DailyHourWorks { get; set; }
        public virtual ICollection<HolidayViewModel> Holidaies { get; set; }


        [DisplayName("سازمان")]
        [Display(Name = "سازمان")]
        [Required(ErrorMessage = "عنوان را انتخاب کنید")]
        public int? CompanyID { get; set; }
    }
}
