using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("جزییات معافیت های مالیاتی")]
    public class TaxExemptionDetail
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }
        /// <summary>
        /// شناسه معافيت مالياتي
        /// </summary>
        [DisplayName("رابط معافیت های مالیاتی")]
        [Display(Name = "رابط معافیتهای مالیاتی")]
        public virtual TaxExemption TaxExemption { get; set; }
        [DisplayName("شناسه معافیت های مالیاتی")]
        [Display(Name = "شناسه معافیت های مالیاتی")]
        public int TaxExemptionID { get; set; }

        /// <summary>
        /// حقوق ماهيانه از
        /// </summary>
        [DisplayName("حقوق ماهيانه از")]
        [Display(Name = "حقوق ماهيانه از")]
        [Required(ErrorMessage ="حقوق ماهیانه را وارد کنید")]
        public long SalariesFrom { get; set; }
        /// <summary>
        /// حقوق ماهيانه تا
        /// </summary>
        [DisplayName("حقوق ماهيانه تا")]
        [Display(Name = "حقوق ماهيانه تا")]
        [Required(ErrorMessage = "حقوق ماهیانه را وارد کنید")]
        public long SalariesTo { get; set; }
        /// <summary>
        /// حقوق ساليانه تا سقف
        /// </summary>
        [DisplayName("حقوق ساليانه تا سقف")]
        [Display(Name = "حقوق ساليانه تا سقف")]
        [Required(ErrorMessage = "حقوق سالیانه را وارد کنید")]
        public long AnnualSalary { get; set; }
        /// <summary>
        /// درآمد مشمول مالیات سالانه پس از کسر معافیت
        /// </summary>
        [DisplayName("درآمد مشمول مالیات سالانه پس از کسر معافیت")]
        [Display(Name = "درآمد مشمول مالیات سالانه پس از کسر معافیت")]
        [Required(ErrorMessage = "درآمد مشمول مالیات سالانه پس از کسر معافیت را وارد کنید")]
        public long SalaryAfterExemp { get; set; }
        /// <summary>
        /// نرخ
        /// </summary>
        [DisplayName("نرخ به درصد")]
        [Display(Name = "نرخ به درصد")]
        [Required(ErrorMessage = "نرخ را وارد کنید")]
        public int Rate { get; set; }
        /// <summary>
        /// مالیات سالانه
        /// </summary>
        [DisplayName("مالیات سالانه")]
        [Display(Name = "مالیات سالانه")]
        [Required(ErrorMessage = "مالیات سالانه را وارد کنید")]
        public long AnnualTax { get; set; }
        /// <summary>
        /// مالیات ماهانه
        /// </summary>
        [DisplayName("مالیات ماهانه")]
        [Display(Name = "مالیات ماهانه")]
        [Required(ErrorMessage = "مالیات ماهانه را وارد کنید")]
        public long MonthlyTax { get; set; }
        /// <summary>
        /// شرح
        /// </summary>
        [DisplayName("توضیحات")]
        [Display(Name = "توضیحات")]
        public string Description { get; set; }
        /// <summary>
        /// سطراول
        /// </summary>
        [DisplayName("سطر اول")]
        [Display(Name = "سطر اول")]
        public bool IsFirst { get; set; }
        /// <summary>
        /// ردیف
        /// </summary>
        [DisplayName("ردیف")]
        [Display(Name = "ردیف")]
        public int RowNumber { get; set; }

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
