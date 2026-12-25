using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("تنظیمات حسابداری")]
    public class AccountingSettings
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        [DisplayName("حساب خالص پرداختنی به پرسنل")]
        [Display(Name = "حساب خالص پرداختنی به پرسنل")]
        [Required(ErrorMessage = "حساب خالص پرداختنی به پرسنل را انتخاب کنید")]
        public int PersonnelRights_PayableAccount_moeinID { get; set; }

        [DisplayName("حساب هزینه گرد کردن حقوق")]
        [Display(Name = "حساب هزینه گرد کردن حقوق")]
        [Required(ErrorMessage = "حساب هزینه گرد کردن حقوق را انتخاب کنید")]
        public int RoundingRights_CostAccount_moeinID { get; set; }

        [DisplayName("حساب پرداخت مالیات بر دستمزد")]
        [Display(Name = "حساب پرداخت مالیات بر دستمزد")]
        [Required(ErrorMessage = "حساب پرداخت مالیات بر دستمزد را انتخاب کنید")]
        public int TaxOnWages_PayableAccount_moeinID { get; set; }

        [DisplayName("حساب پرداختنی بیمه سهم پرسنل")]
        [Display(Name = "حساب پرداختنی بیمه سهم پرسنل")]
        [Required(ErrorMessage = "حساب پرداختنی بیمه سهم پرسنل را انتخاب کنید")]
        public int PersonnelInsuranceContribution_PayableAccount_moeinID { get; set; }

        [DisplayName("حساب هزینه بیمه سهم کارفرما")]
        [Display(Name = "حساب هزینه بیمه سهم کارفرما")]
        [Required(ErrorMessage = "حساب هزینه بیمه سهم کارفرما را انتخاب کنید")]
        public int EmployerInsuranceContribution_CostAccount_moeinID { get; set; }

        [DisplayName("حساب هزینه بیمه بیکاری")]
        [Display(Name = "حساب هزینه بیمه بیکاری")]
        [Required(ErrorMessage = "حساب هزینه بیمه بیکاری را انتخاب کنید")]
        public int UnemploymentInsurance_CostAccount_moeinID { get; set; }

        [DisplayName("حساب پرداختنی بیمه بیکاری")]
        [Display(Name = "حساب پرداختنی بیمه بیکاری")]
        [Required(ErrorMessage = "حساب پرداختنی بیمه بیکاری را انتخاب کنید")]
        public int UnemploymentInsurance_PayableAccount_moeinID { get; set; }

    }
}
