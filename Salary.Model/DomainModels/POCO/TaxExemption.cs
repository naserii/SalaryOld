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
    [DisplayName("معافیت های مالیاتی")]
    public class TaxExemption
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
        [Required(ErrorMessage ="عنوان را وارد کنید")]
        public string Title { get; set; }
        /// <summary>
        /// تاريخ اجرا
        /// </summary>
        [DisplayName("تاريخ اجرا")]
        [Display(Name = "تاريخ اجرا")]
        [Required(ErrorMessage = "تاريخ اجرا را وارد کنید")]
        public DateTime Date { get; set; }

        [NotMapped]
        [DisplayName("تاريخ اجرا")]
        [Display(Name = "تاريخ اجرا")]
        public string Datestr { get; set; }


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
