using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("تنظیمات مرخصی")]
    public class LeaveSetting
    {
        
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        [DisplayName("فرمت")]
        [Display(Name = "فرمت")]
        [Required(ErrorMessage = "فرمت زمانی را وارد کنید")]
        public int Format { get; set; }

        [DisplayName("عامل کارکردی ساعت-دقیقه")]
        [Display(Name = "عامل کارکردی ساعت-دقیقه")]
        [Required(ErrorMessage = "عامل کارکردی ساعت-دقیقه را انتخاب کنید")]
        public int HourMinute_FunctionalFactorID { get; set; }

        [DisplayName("عامل کارکردی روز")]
        [Display(Name = "عامل کارکردی روز")]
        [Required(ErrorMessage = "عامل کارکردی روز را وارد کنید")]
        public int Day_FunctionalFactorID { get; set; }
       
        [DisplayName("هر روز معادل")]
        [Display(Name = "هر روز معادل")]
        [Required(ErrorMessage = "معادل روز را وارد کنید")]
        public int EachDayEquivalent { get; set; }
        
        [DisplayName("اجازه انباشت")]
        [Display(Name = "اجازه انباشت")]
        public bool ToAccumulate { get; set; }

        [DisplayName("استفاده بیش از سقف ماهیانه")]
        [Display(Name = "استفاده بیش از سقف ماهیانه")]
        public bool UseMore { get; set; }

        [DisplayName("تاریخ ویرایش")]
        [Display(Name = "تاریخ ویرایش")]
        public DateTime LastUpdateDate { get; set; }

        [DisplayName("کاربر ویرایش کننده")]
        [Display(Name = "کاربر ویرایش کننده")]
        public int LastUpdateUserID { get; set; }
    }
}
