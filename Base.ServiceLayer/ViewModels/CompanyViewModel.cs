using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.ServiceLayer.ViewModels
{
    public class CompanyViewModel
    {

        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }
        /// <summary>
        /// عنوان شرکت
        /// </summary>


        [DisplayName("نام شرکت")]
        [Display(Name = "نام شرکت")]
        [Required(ErrorMessage="نام شرکت را وارد نمایید")]
        public string CompanyName { get; set; }
        /// <summary>
        /// کد ملی
        /// </summary>
        [DisplayName("کد ملی")]
        [Display(Name = "کد ملی")]
        public string NationalCode { get; set; }
        /// <summary>
        /// شماره اقتصادی
        /// </summary>
        [DisplayName("شماره اقتصادی")]
        [Display(Name = "شماره اقتصادی")]
        public string EconomicNum { get; set; }
        /// <summary>
        /// کدپستی
        /// </summary>
        [DisplayName("کد پستی")]
        [Display(Name = "کد پستی")]
        public string ZipCode { get; set; }
        /// <summary>
        /// آدرس
        /// </summary>
        [DisplayName("آدرس")]
        [Display(Name = "آدرس")]
        public string Address { get; set; }
        /// <summary>
        /// فعال؟
        /// </summary>
        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }
        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int UserID { get; set; }
        [DisplayName("تاریخ ثبت")]
        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; }

        [DisplayName("ضمائم")]
        [Display(Name = "ضمائم")]
        public virtual ICollection<CompanyAttachmentViewModel> CompanyAttachments { get; set; }

        [DisplayName("آرم شرکت")]
        [Display(Name = "آرم شرکت")]
        public string Logo { get; set; }

        [DisplayName("سازمان بالاسری")]
        public int? ParentId { get; set; }
    }
}
