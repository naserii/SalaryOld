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
    [DisplayName("تنظیمات محاسبه بیمه")]
    public class InsuranceCalculationSettings
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        /// <summary>
        /// نوع استخدام
        /// </summary>
        [DisplayName("رابط نوع استخدام")]
        [Display(Name = "رابط نوع استخدام")]
        public virtual HairType HairType { get; set; }

        [DisplayName("نوع استخدام")]
        [Display(Name = "نوع استخدام")]
        [Required(ErrorMessage = "نوع استخدام را انتخاب کنید")]
        public int HairTypeID { get; set; }

        /// <summary>
        /// تاريخ استخدام
        /// </summary>
        [DisplayName("تاريخ اجرا")]
        [Display(Name = "تاريخ اجرا")]
        [Required(ErrorMessage = "تاريخ اجرا را وارد کنید")]
        public DateTime Date { get; set; }

        [NotMapped]
        [DisplayName("تاريخ اجرا")]
        [Display(Name = "تاريخ اجرا")]
        public string DateStr { get; set; }

        /// <summary>
        /// فرمول
        /// </summary>
        [DisplayName("فرمول محاسبه")]
        [Display(Name = "فرمول محاسبه")]
        [Required(ErrorMessage = "فرمول محاسبه را وارد کنید")]
        public string Formula { get; set; }

        [DisplayName("html")]
        [Display(Name = "html")]
        public string Html { get; set; }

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
