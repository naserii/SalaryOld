using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("محاسبات حقوق بیمه")]
    public class SalaryCalculationsInsurance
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

        [DisplayName("حقوق مشمول بیمه")]
        [Display(Name = "حقوق مشمول بیمه")]
        public long SalaryCoveredByInsurance { get; set; }

        [DisplayName("مبلغ استفاده از خودرو")]
        [Display(Name = "مبلغ استفاده از خودرو")]
        public long CarUsagePrice { get; set; }

        [DisplayName("مبلغ استفاده از مسکن")]
        [Display(Name = "مبلغ استفاده از مسکن")]
        public long HouseUsagePrice { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("جمع مبالغ مشمول بیمه")]
        [Display(Name = "جمع مبالغ مشمول بیمه")]
        public long TotalPriceCoveredByInsurance { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("مبلغ بیمه سهم پرسنل")]
        [Display(Name = "مبلغ بیمه سهم پرسنل")]
        public long PersonnelShareInsurancePrice { get; set; }

        [DisplayName("مبلغ بیمه سهم کارفرما")]
        [Display(Name = "مبلغ بیمه سهم کارفرما")]
        public long EmployerShareInsurancePrice { get; set; }

        [DisplayName("مبلغ بیمه بیکاری")]
        [Display(Name = "مبلغ بیمه بیکاری")]
        public long UnemploymentInsurancePrice { get; set; }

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
