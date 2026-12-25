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
    public class Permissions
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        [DisplayName("شناسه کاربر")]
        [Display(Name = "شناسه کاربر")]
        public int UserID { get; set; }


        [DisplayName("شناسه ایتم")]
        [Display(Name = "شناسه ایتم")]
        public int ObjectID { get; set; }

    }
}
