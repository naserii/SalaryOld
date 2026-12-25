using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("انواع شغل")]
    public class JobsType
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
        /// كد شغل
        /// </summary>
        [DisplayName("کد شغل")]
        [Display(Name = "کد شغل")]
        [Required(ErrorMessage = "کد شغل را وارد کنید")]
        public string JobCode { get; set; }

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
