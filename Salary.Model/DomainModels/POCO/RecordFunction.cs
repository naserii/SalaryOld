using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("ثبت کارکرد")]
    public class RecordFunction
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }
        /// <summary>
        /// سال
        /// </summary>
        [DisplayName("سال")]
        [Display(Name = "سال")]
        [Required(ErrorMessage = "سال را انتخاب کنید")]
        public int Year { get; set; }
        /// <summary>
        /// ماه
        /// </summary>
        [DisplayName("ماه")]
        [Display(Name = "ماه")]
        [Required(ErrorMessage = "ماه را انتخاب کنید")]
        public int Month { get; set; }

        /// <summary>
        /// عامل کارکردی
        /// </summary>
        [DisplayName("رابط عامل کارکردی")]
        [Display(Name = "رابط عامل کارکردی")]
        public virtual FunctionalFactor FunctionalFactor { get; set; }
        [DisplayName("عامل کارکردی")]
        [Display(Name = "عامل کارکردی")]
        [Required(ErrorMessage = "عامل کارکردی را انتخاب کنید")]
        public int FunctionalFactorID { get; set; }


        [DisplayName("پرسنل")]
        [Display(Name = "پرسنل")]
        [Required(ErrorMessage = "پرسنل را انتخاب کنید")]
        public int PersonnelID { get; set; }
        

        /// <summary>
        /// تعداد
        /// </summary>
        [DisplayName("تعداد")]
        [Display(Name = "تعداد")]
        [Required(ErrorMessage = "تعداد را انتخاب کنید")]
        public int Number { get; set; }

        /// <summary>
        /// ساعت
        /// </summary>
        [DisplayName("ساعت")]
        [Display(Name = "ساعت")]
        [Required(ErrorMessage = "ساعت را انتخاب کنید")]
        public int Hour { get; set; }

        /// <summary>
        /// دقیقه
        /// </summary>
        [DisplayName("دقیقه")]
        [Display(Name = "دقیقه")]
        [Required(ErrorMessage = "دقیقه را انتخاب کنید")]
        public int Min { get; set; }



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
