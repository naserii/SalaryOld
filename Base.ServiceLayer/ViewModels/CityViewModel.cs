using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.ServiceLayer.ViewModels
{
    public class CityViewModel
    {

        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("نام شهر")]
        [Display(Name = "نام شهر")]
        [Required(ErrorMessage = "نام شهر را وارد کنید")]
        public string CityName { get; set; }
        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }
        /// <summary>
        /// شناسه استان به عنوان کلید خارجی
        /// </summary>
        //[DisplayName("استان")]
        //[Display(Name = "استان")]
        //[ScaffoldColumn(false)]
        //[Bindable(false)]
        //public virtual ProvinceViewModel Province { get; set; }
        /// <summary>
        ///شناسه استان به عنوان کلید خارجی
        /// </summary>
        [DisplayName("استان")]
        [Display(Name = "استان")]
        [Required(ErrorMessage = "استان را انتخاب کنید")]
        public int ProvinceID { get; set; }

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
