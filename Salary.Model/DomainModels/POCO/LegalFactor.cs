using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("عوامل حقوقی")]
    public class LegalFactor
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        /// <summary>
        /// عنوان
        /// </summary>
        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "عنوان را وارد کنید")]
        public string Title { get; set; }
      
        /// <summary>
        /// مشمول ماليات
        /// </summary>
        [DisplayName("مشمول ماليات")]
        [Display(Name = "مشمول ماليات")]
        [Required(ErrorMessage = "مشمول ماليات میباشد یا خیر؟")]
        public bool IsTaxable { get; set; }
       
        /// <summary>
        /// مشمول بيمه
        /// </summary>
        [DisplayName("مشمول بيمه")]
        [Display(Name = "مشمول بيمه")]
        [Required(ErrorMessage = "مشمول بيمه میباشد یا خیر؟")]
        public bool IsInsuranceable { get; set; }

        /// <summary>
        /// نوع اثر(مزايا/كسورات)
        /// </summary>
        [DisplayName("نوع اثر")]
        [Display(Name = "نوع اثر")]
        [Required(ErrorMessage = "نوع اثر را انتخاب کنید")]
        public int KindID { get; set; }
        
        /// <summary>
        /// وضعيت استمرار(مستمر/غيرمستمر)
        /// </summary>
        [DisplayName("وضعيت استمرار")]
        [Display(Name = "وضعيت استمرار")]
        [Required(ErrorMessage = "وضعيت استمرار را انتخاب کنید")]
        public int ContinutyID { get; set; }
        
        /// <summary>
        /// وضعيت نقدي(نقدي/غيرنقدي)
        /// </summary>
        [DisplayName("وضعيت نقدي")]
        [Display(Name = "وضعيت نقدي")]
        [Required(ErrorMessage = "وضعيت نقدي را انتخاب کنید")]
        public int CashItemID { get; set;}
        
        /// <summary>
        /// ماهيت عامل(ماهيانه/عيدي/سنوات/مرخصي)
        /// </summary>
        [DisplayName("ماهيت عامل")]
        [Display(Name = "ماهيت عامل")]
        [Required(ErrorMessage = "ماهيت عامل را انتخاب کنید")]
        public int NatureID { get; set; }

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
