using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Base.ServiceLayer.ViewModels
{
    public class NaturalPersonWorkHistoryViewModel
    {
        public int ID { get; set; }
        
        public virtual NaturalPersonViewModel NaturalPerson { get; set; }
        public int NaturalPersonID { get; set; }

        [DisplayName("سمت")]
        [Display(Name = "سمت")]
        public string Role { get; set; }

        [DisplayName("نام شرکت")]
        [Display(Name = "نام شرکت")]
        public string CompanyName { get; set; }

        [DisplayName("حقوق")]
        [Display(Name = "حقوق")]
        public long? Salary { get; set; }
        
        [DisplayName("تاریخ شروع به کار")]
        [Display(Name = "تاریخ شروع به کار")]
        public DateTime? StartDate { get; set; }

        [DisplayName("تاریخ شروع به کار")]
        [Display(Name = "تاریخ شروع به کار")]
        public string StartDateStr { get; set; }

        [DisplayName("تاریخ خاتمه کار")]
        [Display(Name = "تاریخ خاتمه کار")]
        public DateTime? EndDate { get; set; }

        [DisplayName("تاریخ خاتمه کار")]
        [Display(Name = "تاریخ خاتمه کار")]
        public string EndDateStr { get; set; }
     
        [DisplayName("علت ترک شغل")]
        [Display(Name = "علت ترک شغل")]
        public string ExitBecause { get; set; }

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }
        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
