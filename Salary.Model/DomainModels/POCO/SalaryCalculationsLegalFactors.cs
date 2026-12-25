using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("عوامل حقوقی مستمر و غیر مستمر")]
    public class SalaryCalculationsLegalFactors
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        [DisplayName("سال")]
        [Display(Name = "سال")]
        [Required(ErrorMessage = "سال را انتخاب کنید")]
        public int Year { get; set; }

        [DisplayName("ماه")]
        [Display(Name = "ماه")]
        [Required(ErrorMessage = "ماه را انتخاب کنید")]
        public int Month { get; set; }

        [DisplayName("پرسنل")]
        [Display(Name = "پرسنل")]
        [Required(ErrorMessage = "پرسنل را انتخاب کنید")]
        public int PersonnelID { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("عامل حقوقی")]
        [Display(Name = "عامل حقوقی")]
        public virtual LegalFactor LegalFactor { get; set; }

        [DisplayName("عامل حقوقی")]
        [Display(Name = "عامل حقوقی")]
        [Required(ErrorMessage = "عامل حقوقی را انتخاب کنید")]
        public int LegalFactorID { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("حکم استخدامی")]
        [Display(Name = "حکم استخدامی")]
        public virtual EmploymentSentence EmploymentSentence { get; set; }

        [DisplayName("حکم استخدامی")]
        [Display(Name = "حکم استخدامی")]
        public int EmploymentSentenceID { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("وضعيت استمرار")]
        [Display(Name = "وضعيت استمرار")]
        public int ContinutyID { get; set; }

        [DisplayName("مبلغ")]
        [Display(Name = "مبلغ")]
        public long Price { get; set; }

        [DisplayName("توضیحات")]
        [Display(Name = "توضیحات")]
        public string Description { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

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

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

    }
}
