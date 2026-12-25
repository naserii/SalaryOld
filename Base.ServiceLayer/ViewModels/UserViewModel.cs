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
    public class UserViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("نوع کاربر")]
        [Display(Name = "نوع کاربر")]
        public int Type { get; set; }

        [DisplayName("نام کاربری")]
        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "نام کاربری را وارد کنید")]
        public string UserName { get; set; }

        [DisplayName("کلمه عبور")]
        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "کلمه عبور را وارد کنید")]
        [MinLength(6, ErrorMessage = "کلمه عبور حداقل شش حرف بایستی باشد")]
        public string Pass { get; set; }

        [DisplayName("تکرار کلمه عبور")]
        [Display(Name = "تکرار کلمه عبور")]
        [Required(ErrorMessage = "تکرار کلمه عبور را وارد کنید")]
        [MinLength(6, ErrorMessage = "تکرار کلمه عبور حداقل شش حرف بایستی باشد")]
        public string RePass { get; set; }

        public byte[] Password { get; set; }

        [DisplayName("ماژول ها")]
        [Display(Name = "ماژول ها")]
        public string Mojule { get; set; }

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }

        [DisplayName("وضعیت")]
        [Display(Name = "وضعیت")]
        public int Status { get; set; }

        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int UserID { get; set; }

        [DisplayName("تاریخ ثبت")]
        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; }

        [DisplayName("آخرین بازدید")]
        [Display(Name = "آخرین بازدید")]
        public DateTime LastSeen { get; set; }

        [DisplayName("شخص حقیقی")]
        [Display(Name = "شخص حقیقی")]
        public virtual NaturalPersonViewModel NaturalPerson { get; set; }

        [DisplayName("شخص حقیقی")]
        [Display(Name = "شخص حقیقی")]
        [Required(ErrorMessage = "شخص حقیقی را وارد کنید")]
        public int NaturalPersonID { get; set; }

        public int? OrganizationChartID { get; set; }
        public int? OrganizationRoleID { get; set; }


        [DisplayName("مدیر سیستم")]
        [Display(Name = "مدیر سیستم")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public bool Admin { get; set; }
    }
}
