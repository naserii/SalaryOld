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

    [DisplayName("جزییات کسورات توافقی")]
    public class DeducationDealDetail
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }
        /// <summary>
        /// شناسه جدول کسورات توافقی
        /// </summary>
        [DisplayName("رابط کسورات توافقی")]
        [Display(Name = "رابط کسورات توافقی")]
        public virtual DeducationDeal DeducationDeal { get; set; }
        [Display(Name = "شناسه جدول کسورات توافقی")]
        [DisplayName("شناسه جدول کسورات توافقی")]
        public int DeducationDealID { get; set; }
        /// <summary>
        /// شماره قسط
        /// </summary>
        [DisplayName("شماره قسط")]
        [Display(Name = "شماره قسط")]
        [Required(ErrorMessage = "شماره قسط را وارد کنید")]
        public int InstallmentNumber { get; set; }
        /// <summary>
        /// مبلغ قسط
        /// </summary>
        [DisplayName("مبلغ قسط")]
        [Display(Name = "مبلغ قسط")]
        [Required(ErrorMessage = "مبلغ قسط را وارد کنید")]
        public long Amount { get; set; }
        /// <summary>
        /// تاريخ
        /// </summary>
        [DisplayName("تاریخ")]
        [Display(Name = "تاریخ")]
        [Required(ErrorMessage = "تاریخ را وارد کنید")]
        public DateTime Date { get; set; }

        [NotMapped]
        [DisplayName("تاريخ")]
        [Display(Name = "تاريخ")]
        public string Datestr { get; set; }

        [NotMapped]
        [DisplayName("تاریخ پرداخت")]
        [Display(Name = "تاریخ پرداخت")]
        public string PeymentDateStr { get; set; }

        [NotMapped]
        [DisplayName("وضعیت پرداخت")]
        [Display(Name = "وضعیت پرداخت")]
        public bool PeymentStatus { get; set; }
    }
}
