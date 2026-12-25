using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("مرخصی پرسنل")]
    public class PersonnelLeaves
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
        //مرخصی استحقاقی این ماه

        [DisplayName("روز")]
        [Display(Name = "روز")]
        [Required(ErrorMessage = "روز را وارد کنید")]
        public int PaidLeaveDay { get; set; }

        [DisplayName("ساعت")]
        [Display(Name = "ساعت")]
        [Required(ErrorMessage = "ساعت را وارد کنید")]
        public int PaidLeaveHour { get; set; }

        [DisplayName("دقیقه")]
        [Display(Name = "دقیقه")]
        [Required(ErrorMessage = "دقیقه را وارد کنید")]
        public int PaidLeaveMin { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
        //مرخصی استفاده شده این ماه

        [DisplayName("روز")]
        [Display(Name = "روز")]
        [Required(ErrorMessage = "روز را وارد کنید")]
        public int ThisMonthLeaveDay { get; set; }

        [DisplayName("ساعت")]
        [Display(Name = "ساعت")]
        [Required(ErrorMessage = "ساعت را وارد کنید")]
        public int ThisMonthLeaveHour { get; set; }

        [DisplayName("دقیقه")]
        [Display(Name = "دقیقه")]
        [Required(ErrorMessage = "دقیقه را وارد کنید")]
        public int ThisMonthLeaveMin { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
        //مانده مرخصی

        [DisplayName("روز")]
        [Display(Name = "روز")]
        [Required(ErrorMessage = "روز را وارد کنید")]
        public int RemainLeaveDay { get; set; }

        [DisplayName("ساعت")]
        [Display(Name = "ساعت")]
        [Required(ErrorMessage = "ساعت را وارد کنید")]
        public int RemainLeaveHour { get; set; }

        [DisplayName("دقیقه")]
        [Display(Name = "دقیقه")]
        [Required(ErrorMessage = "دقیقه را وارد کنید")]
        public int RemainLeaveMin { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
        //طلب مرخصی

        [DisplayName("روز")]
        [Display(Name = "روز")]
        [Required(ErrorMessage = "روز را وارد کنید")]
        public int QuestLeaveDay { get; set; }

        [DisplayName("ساعت")]
        [Display(Name = "ساعت")]
        [Required(ErrorMessage = "ساعت را وارد کنید")]
        public int QuestLeaveHour { get; set; }

        [DisplayName("دقیقه")]
        [Display(Name = "دقیقه")]
        [Required(ErrorMessage = "دقیقه را وارد کنید")]
        public int QuestLeaveMin { get; set; }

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
