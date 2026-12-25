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
    public class SubGroupViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "عنوان را وارد کنید")]
        public string Title { get; set; }

        [DisplayName("گروه والد")]
        [Display(Name = "گروه والد")]
        public int? ParentID { get; set; }

        [DisplayName("ماهیت")]
        [Display(Name = "ماهیت")]
        public int? Nature { get; set; }

        [DisplayName("ماهیت")]
        [Display(Name = "ماهیت")]
        public string NatureTitle { get; set; }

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
