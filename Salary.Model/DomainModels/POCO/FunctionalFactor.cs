using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("عوامل کارکردی")]
    public class FunctionalFactor
    {
       
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }
        
        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        [Required(ErrorMessage ="عنوان را وارد کنید")]
        public string Title { get; set; }

        [DisplayName("شرح")]
        [Display(Name = "شرح")]
        public string Description { get; set; }

        [DisplayName("فرمت")]
        [Display(Name = "فرمت")]
        [Required(ErrorMessage = "فرمت را انتخاب کنید")]
        public int TypeID { get; set; }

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
