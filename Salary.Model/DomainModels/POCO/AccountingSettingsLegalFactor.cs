using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("تنظیمات حسابداری عوامل حقوقی")]
    public class AccountingSettingsLegalFactor
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        [DisplayName("حساب معین")]
        [Display(Name = "حساب معین")]
        [Required(ErrorMessage = "حساب معین را انتخاب کنید")]
        public int moeinID { get; set; }

        [DisplayName("رابط عامل حقوقی")]
        [Display(Name = "رابط عامل حقوقی")]
        public virtual LegalFactor LegalFactor { get; set; }

        [DisplayName("عامل حقوقی")]
        [Display(Name = "عامل حقوقی")]
        [Required(ErrorMessage = "عامل حقوقی را انتخاب کنید")]
        public int LegalFactorID { get; set; }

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
