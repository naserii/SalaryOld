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
    public class CostCenterViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("عنوان مرکز هزینه")]
        [Display(Name = "عنوان مرکز هزینه")]
        [Required(ErrorMessage = "عنوان مرکز هزینه را وارد کنید")]
        public string Title { get; set; }

        [DisplayName("عنوان لاتین مرکز هزینه")]
        [Display(Name = "عنوان لاتین مرکز هزینه")]
        [Required(ErrorMessage = "عنوان لاتین مرکز هزینه را وارد کنید")]
        public string LatinTitle { get; set; }
        
        [DisplayName("نوع مرکز هزینه")]
        [Display(Name = "نوع مرکز هزینه")]
        [Required(ErrorMessage = "نوع مرکز هزینه را انتخاب کنید")]
        public string CostCenterType { get; set; }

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
