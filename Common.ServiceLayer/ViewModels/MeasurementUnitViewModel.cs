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
    public class MeasurementUnitViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("عنوان واحد اندازه گیری")]
        [Display(Name = "عنوان واحد اندازه گیری")]
        [Required(ErrorMessage = "عنوان را وارد کنید")]
        public string Title { get; set; }      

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
