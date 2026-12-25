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
    [DisplayName("حکم کارگزینی")]
    public class StaffingRulling
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        [DisplayName("پرسنل")]
        [Display(Name = "پرسنل")]
        [Required(ErrorMessage = "پرسنل را انتخاب کنید")]
        public int PersonnelID { get; set; }

        [DisplayName("رابط نوع استخدام")]
        [Display(Name = "رابط نوع استخدام")]
        public virtual HairType HairType { get; set; }

        [DisplayName("نوع استخدام")]
        [Display(Name = "نوع استخدام")]
        [Required(ErrorMessage = "نوع استخدام را انتخاب کنید")]
        public int HairTypeID { get; set; }
      
        [DisplayName("رابط نوع شغل")]
        [Display(Name = "رابط نوع شغل")]
        public virtual JobsType JobsType { get; set; }

        [DisplayName("نوع شغل")]
        [Display(Name = "نوع شغل")]
        [Required(ErrorMessage = "نوع شغل را انتخاب کنید")]
        public int JobTypeID { get; set; }

        [DisplayName("مركز هزينه")]
        [Display(Name = "مركز هزينه")]
        [Required(ErrorMessage = "مركز هزينه را انتخاب کنید")]
        public int CostCenterID { get; set; }
      
        [DisplayName("تاريخ اجرا")]
        [Display(Name = "تاريخ اجرا")]
        [Required(ErrorMessage = "تاريخ اجرا را وارد کنید")]
        public DateTime EffectiveDate { get; set; }

        [NotMapped]
        [DisplayName("تاريخ اجرا")]
        [Display(Name = "تاريخ اجرا")]
        public string EffectiveDatestr { get; set; }

        [DisplayName("تاريخ ثبت")]
        [Display(Name = "تاريخ ثبت")]
        [Required(ErrorMessage = "تاريخ ثبت را وارد کنید")]
        public DateTime RegisterDate { get; set; }

        [NotMapped]
        [DisplayName("تاريخ ثبت")]
        [Display(Name = "تاريخ ثبت")]
        public string RegisterDatestr { get; set; }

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
