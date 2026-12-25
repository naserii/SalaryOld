using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("دسترسی ها")]
    public class SecurityObjects
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        [DisplayName("شناسه والد")]
        [Display(Name = "شناسه والد")]
        public int? Parent_ID { get; set; }

        [DisplayName("سیستم")]
        [Display(Name = "سیستم")]
        public string System { get; set; }
        
        [DisplayName("نام")]
        [Display(Name = "نام")]
        public string Controller { get; set; }

        [DisplayName("عملیات")]
        [Display(Name = "عملیات")]
        public string Action { get; set; }
        
        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [DisplayName("نوع")]
        [Display(Name = "نوع")]
        public string Type { get; set; }

        [DisplayName("بخش")]
        [Display(Name = "بخش")]
        public string Section { get; set; }
    }
}
