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
    public class LegalPersonViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }
        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }

        [DisplayName("مشتری")]
        [Display(Name = "مشتری")]
        public bool IsCustomer { get; set; }

        [DisplayName("واسط فروش")]
        [Display(Name = "واسط فروش")]
        public bool IsSalesAgent { get; set; }

        [DisplayName("تامین کننده")]
        [Display(Name = "تامین کننده")]
        public bool IsProvider { get; set; }

        [DisplayName("دیگر")]
        [Display(Name = "دیگر")]
        public bool Other { get; set; }

        [DisplayName("پیمانکار")]
        [Display(Name = "پیمانکار")]
        public bool IsContractor { get; set; }

        [DisplayName("نام شرکت")]
        [Display(Name = "نام شرکت")]
        [Required(ErrorMessage = "نام شرکت را وارد کنید")]
        public string CompanyName { get; set; }

      

        [DisplayName("شماره ثبت شرکت")]
        [Display(Name = "شماره ثبت شرکت")]
        //[Required(ErrorMessage = "شماره ثبت شرکت را وارد کنید")]
        public string RegNo { get; set; }
        
      

      

     

        [DisplayName("سمت")]
        [Display(Name = "سمت")]
        public string PositionStr { get; set; }

        [DisplayName("عنوان نمایشی")]
        [Display(Name = "عنوان نمایشی")]
        //[Required(ErrorMessage = "عنوان نمایشی را وارد کنید")]
        public string DramaticTitle { get; set; }

        [DisplayName("کد شناسایی")]
        [Display(Name = "کد شناسایی")]
        public int? IdentificationCode { get; set; }

        [DisplayName("شخص مرتبط")]
        [Display(Name = "شخص مرتبط")]
        public string PersonLinked { get; set; }

        [DisplayName("سمت شخص مرتبط")]
        [Display(Name = "سمت شخص مرتبط")]
        public string PersonRoleLinked { get; set; }

        [DisplayName("تلفن شخص مرتبط")]
        [Display(Name = "تلفن شخص مرتبط")]
        public string TelLinked { get; set; }

        [DisplayName("کد شناسه ملی")]
        [Display(Name = "کد شناسه ملی")]
        public string InterNationalCode { get; set; }
        
        
        [DisplayName("نوع تامین کننده")]
        [Display(Name = "نوع تامین کننده")]
        public int? ProviderID { get; set; }
        public virtual ProviderViewModel Provider { get; set; }        

        [DisplayName("گروه مشتری")]
        [Display(Name = "گروه مشتری")]
        public int? CustomerGroupID { get; set; }
        public virtual CustomerGroupViewModel CustomerGroup { get; set; }
     
        [DisplayName("واسط فروش")]
        [Display(Name = "واسط فروش")]
        public int? SalesAgentID { get; set; }
        public virtual LegalNaturalTypeViewModel SalesAgent { get; set; }

        public PersonAdditionalInfoViewModel PersonAdditionalInfo { get; set; }

        public virtual ICollection<LegalNaturalTypeViewModel> LegalNaturalTypes { get; set; }


    }
}
