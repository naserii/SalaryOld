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

namespace Common.ServiceLayer.ViewModels
{
    public class WareSettingViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("کد گذاری اتوماتیک")]
        [Display(Name = "کد گذاری اتوماتیک")]
        public bool EncodedType { get; set; }

        [DisplayName("طول زیر گروه اصلی")]
        [Display(Name = "طول زیر گروه اصلی")]
        [Required(ErrorMessage = "طول زیر گروه اصلی را وارد کنید")]
        public int MainGroupLength { get; set; }

        [DisplayName("طول زیر گروه فرعی")]
        [Display(Name = "طول زیر گروه فرعی")]
        [Required(ErrorMessage = "طول زیر گروه فرعی را وارد کنید")]
        public int SubGroupLength { get; set; }

        [DisplayName("شروع شماره گذاری")]
        [Display(Name = "شروع شماره گذاری")]
        [Required(ErrorMessage = "شروع شماره گذاری را وارد کنید")]
        public int StartNum { get; set; }

        [DisplayName("کد ثابت")]
        [Display(Name = "کد ثابت")]
        [Required(ErrorMessage = "کد ثابت را وارد کنید")]
        public int FixedCode { get; set; }

        [DisplayName("اختصاص کالا به چند گروه")]
        [Display(Name = "اختصاص کالا به چند گروه")]
        public bool MultiGroupAssigned { get; set; }

        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int UserID { get; set; }

        [DisplayName("تاریخ ثبت")]
        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; }
    }
}
