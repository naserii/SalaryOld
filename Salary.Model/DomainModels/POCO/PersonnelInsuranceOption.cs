using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("تنظیمات پرسنل(بیمه پذیر)")]
    public class PersonnelInsuranceOption
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        /// <summary>
        /// شناسه كاربر
        /// </summary>
         [DisplayName("رابط تنظیمات پرسنل")]
        [Display(Name = "رابط تنظیمات پرسنل")]
        public virtual PersonnelOption PersonnelOption { get; set; }
        [DisplayName("رابط تنظیمات پرسنل")]
        [Display(Name = "رابط تنظیمات پرسنل")]
        public int PersonnelOptionlID { get; set; }
        /// <summary>
        /// تاريخ موثر
        /// </summary>
        [DisplayName("تاريخ موثر")]
        [Display(Name = "تاريخ موثر")]
        [Required(ErrorMessage = "تاريخ موثر را وارد کنید")]
        public DateTime EffectiveDate { get; set; }

        [NotMapped]
        [DisplayName("تاريخ موثر")]
        [Display(Name = "تاريخ موثر")]
        public string EffectiveDatestr { get; set; }


        /// <summary>
        /// سهم بیمه پرسنل
        /// </summary>
        [DisplayName("سهم بیمه پرسنل")]
        [Display(Name = "سهم بیمه پرسنل")]
        [Required(ErrorMessage = "سهم بیمه پرسنل را وارد کنید")]
        public int PersonnelInsuranceCont { get; set; }
        /// <summary>
        /// سهم بیمه کارفرما
        /// </summary>
        [DisplayName("سهم بیمه کارفرما")]
        [Display(Name = "سهم بیمه کارفرما")]
        [Required(ErrorMessage = "سهم بیمه کارفرما را وارد کنید")]
        public int EmployerInsuranceCont { get; set; }
        /// <summary>
        /// سهم بیمه بیکاری
        /// </summary>
        [DisplayName("سهم بیمه بیکاری")]
        [Display(Name = "سهم بیمه بیکاری")]
        [Required(ErrorMessage = "سهم بیمه بیکاری را وارد کنید")]
        public int UnemploymentInsuranceCont { get; set; }

        [DisplayName("تاریخ ایجاد")]
        [Display(Name = "تاریخ ایجاد")]
        public DateTime CreateDate { get; set; }


        [DisplayName("کاربر ایجاد کننده")]
        [Display(Name = "کاربر ایجاد کننده")]
        public int CreateUserID { get; set; }


        [DisplayName("تاریخ ویرایش")]
        [Display(Name = "تاریخ ویرایش")]
        public DateTime LastUpdateDate { get; set; }



        [DisplayName("کاربر ویرایش کننده")]
        [Display(Name = "کاربر ویرایش کننده")]
        public int LastUpdateUserID { get; set; }
    }
}
