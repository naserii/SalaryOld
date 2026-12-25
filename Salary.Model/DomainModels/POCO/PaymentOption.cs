using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("تنظیمات کسر-اضافه پرداخت")]
    public class PaymentOption
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        /// <summary>
        /// عنوان كسر پرداخت
        /// </summary>
        [DisplayName("عنوان كسر پرداخت")]
        [Display(Name = "عنوان كسر پرداخت")]
        [Required(ErrorMessage = "عنوان كسر پرداخت را وارد کنید")]
        public string PayDeducationTitle { get; set; }
        /// <summary>
        /// عنوان اضافه پرداخت
        /// </summary>
        [DisplayName("عنوان اضافه پرداخت")]
        [Display(Name = "عنوان اضافه پرداخت")]
        [Required(ErrorMessage = "عنوان اضافه پرداخت را وارد کنید")]
        public string OverPaymentTtile { get; set; }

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
