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
    public class MainGroupViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("گروه والد")]
        [Display(Name = "گروه والد")]
        public int? ParentID { get; set; }

        [DisplayName("ماهیت")]
        [Display(Name = "ماهیت")]
        public int? Nature { get; set; }

        [DisplayName("ماهیت")]
        [Display(Name = "ماهیت")]
        public string NatureTitle { get; set; }

        [DisplayName("کد ماهیت")]
        [Display(Name = "کد ماهیت")]
        public int? NatureCode { get; set; }

        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        public string Title { get; set; }
        
        [DisplayName("کد")]
        [Display(Name = "کد")]
        public string Code { get; set; }

        [DisplayName("کد زیر گروه")]
        [Display(Name = "کد زیر گروه")]
        public string SubGroupCode { get; set; }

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
