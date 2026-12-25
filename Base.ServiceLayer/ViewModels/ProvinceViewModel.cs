using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.ServiceLayer.ViewModels
{
    public class ProvinceViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }
        /// <summary>
        /// نام استان
        /// </summary>
        [DisplayName("نام استان")]
        [Display(Name = "نام استان")]
        [Required(ErrorMessage = "نام استان را وارد کنید")]
        public string ProvinceName { get; set; }
        /// <summary>
        /// فعال بودن
        /// </summary>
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

        /// <summary>
        /// کشور
        /// </summary>
        //public CountryViewModel Country { get; set; }

        [DisplayName("کشور")]
        [Display(Name = "کشور")]
        [Required(ErrorMessage = "کشور را انتخاب کنید")]
        public int CountryId { get; set; }


    }
}
