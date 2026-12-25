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
    [DisplayName("حکم استخدامی پرسنل")]
    public class EmploymentSentence
    {
      
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }
      
        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("رابط انواع استخدام")]
        [Display(Name = "رابط انواع استخدام")]
        public virtual HairType HairType { get; set; }

        [DisplayName("نوع استخدام")]
        [Display(Name = "نوع استخدام")]
        [Required(ErrorMessage = "نوع استخدام را انتخاب کنید")]
        public int HairTypeID { get; set; }

        [DisplayName("رابط عامل حقوقی")]
        [Display(Name = "رابط عامل حقوقی")]
        public virtual LegalFactor LegalFactor { get; set; }

        [DisplayName("عامل حقوقی")]
        [Display(Name = "عامل حقوقی")]
        [Required(ErrorMessage = "عامل حقوقی را انتخاب کنید")]
        public int LegalFactorID { get; set; }

        [DisplayName("ماهیت")]
        [Display(Name = "ماهیت")]
        [Required(ErrorMessage = "ماهیت را انتخاب کنید")]
        public int NatureID { get; set; }

        [DisplayName("فرمول")]
        [Display(Name = "فرمول")]
        public string Formula { get; set; }

        [DisplayName("html")]
        [Display(Name = "html")]
        public string Html { get; set; }

        [DisplayName("تاریخ اجرا")]
        [Display(Name = "تاریخ اجرا")]
        public DateTime Date { get; set; }

        [DisplayName("تاریخ اجرا")]
        [Display(Name = "تاریخ اجرا")]
        [NotMapped]
        public string DateStr { get; set; }
        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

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
