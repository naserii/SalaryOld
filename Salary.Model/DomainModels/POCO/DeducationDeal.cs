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
    [DisplayName("کسورات توافقی")]
    public class DeducationDeal
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }
        /// <summary>
        /// شناسه كاربر
        /// </summary>
        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        [Required]
        public int PersonnelID { get; set; }
        /// <summary>
        /// شناسه جدول نوع کسورات
        /// </summary>
        [Display(Name = "رابط نوع کسورات")]
        [DisplayName("رابط نوع کسورات")]
        public virtual DeducationDealType DeducationDealType { get; set; }

        [Display(Name = "نوع کسورات")]
        [DisplayName("نوع کسورات")]
        public int DeducationDealTypelID { get; set; }
        /// <summary>
        /// كل مبلغ
        /// </summary>
        [DisplayName("مبلغ کل")]
        [Display(Name = "مبلغ کل")]
        [Required(ErrorMessage = "مبلغ کل را وارد کنید")]
        public long TotalPrice { get; set; }
        /// <summary>
        /// تعداد قسط
        /// </summary>
        [DisplayName("تعداد قسط")]
        [Display(Name = "تعداد قسط")]
        [Required(ErrorMessage = "تعداد قسط را وارد کنید")]
        public int NumberOfInstallments { get; set; }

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

        [NotMapped]
        [DisplayName("تعداد قسط پرداخت شده")]
        [Display(Name = "تعداد قسط پرداخت شده")]
        public int NumberOfPaidInstallments { get; set; }

        [NotMapped]
        [DisplayName("تعداد قسط باقیمانده")]
        [Display(Name = "تعداد قسط باقیمانده")]
        public int NumberOfNotPaidInstallments { get; set; }
    }
}
