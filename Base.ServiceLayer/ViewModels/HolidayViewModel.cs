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
    public class HolidayViewModel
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


        [DisplayName("روز")]
        [Display(Name = "روز")]
        [Required(ErrorMessage = "روز را انتخاب کنید")]
        public DateTime? Day { get; set; }

        [DisplayName("روز")]
        [Display(Name = "روز")]
        public string DayStr { get; set; }


        public virtual OrganizationCalenderViewModel OrganizationCalender { get; set; }

        [DisplayName("تقویم سازمانی")]
        [Display(Name = "تقویم سازمانی")]
        [Required(ErrorMessage = "تقویم سازمانی را انتخاب کنید")]
        public int OrganizationCalenderID { get; set; }

       
    }
}
