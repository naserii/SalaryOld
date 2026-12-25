using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("تسویه حساب")]
    public class Settlements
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

        [DisplayName("جمع حقوق و مزایا پرداختی")]
        [Display(Name = "جمع حقوق و مزایا پرداختی")]
        public long Payable { get; set; }

        [DisplayName("جمع کسورات")]
        [Display(Name = "جمع کسورات")]
        public long Deduction { get; set; }

        [DisplayName("خالص پرداختی")]
        [Display(Name = "خالص پرداختی")]
        public long NetPayable { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("کسورات پرداخت")]
        [Display(Name = "کسورات پرداخت")]
        public long PeymentsDeduction { get; set; }

        [DisplayName("اضافات پرداخت")]
        [Display(Name = "اضافات پرداخت")]
        public long PeymentsPayable { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("جمع کل مزایای مشمول مالیات")]
        [Display(Name = "جمع کل مزایای مشمول مالیات")]
        public long TotalSalaryPriceIncludeTax { get; set; }

        [DisplayName("مبلغ مالیات")]
        [Display(Name = "مبلغ مالیات")]
        public long TaxPrice { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
        //طلب مرخصی

        [DisplayName("روز")]
        [Display(Name = "روز")]
        public int QuestLeaveDay { get; set; }

        [DisplayName("ساعت")]
        [Display(Name = "ساعت")]
        public int QuestLeaveHour { get; set; }

        [DisplayName("دقیقه")]
        [Display(Name = "دقیقه")]
        public int QuestLeaveMin { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("تایید شده")]
        [Display(Name = "تایید شده")]
        public bool IsConfirm { get; set; }

        [DisplayName("تاریخ تایید")]
        [Display(Name = "تاریخ تایید")]
        public DateTime? ConfirmDate { get; set; }

        [DisplayName("تاریخ تایید")]
        [Display(Name = "تاریخ تایید")]
        public string ConfirmDateStr { get; set; }

        [DisplayName("کاربر تایید کننده")]
        [Display(Name = "کاربر تایید کننده")]
        public int? ConfirmUserID { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        [DisplayName("وضعیت سند حسابداری")]
        [Display(Name = "وضعیت سند حسابداری")]
        public bool AccountingDocStatus { get; set; }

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
