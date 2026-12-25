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
    public class NaturalPersonViewModel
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
        
        [DisplayName("تامیین کننده")]
        [Display(Name = "تامین کننده")]
        public bool IsProvider { get; set; }
        
        [DisplayName("پرسنل")]
        [Display(Name = "پرسنل")]
        public bool IsPersonnel { get; set; }
        
        [DisplayName("دیگر")]
        [Display(Name = "دیگر")]
        public bool Other { get; set; }

        [DisplayName("پیمانکار")]
        [Display(Name = "پیمانکار")]
        public bool IsContractor { get; set; }

        [DisplayName("کد شخص")]
        [Display(Name = "کد شخص")]
        public int? IdentificationCode { get; set; }

        [DisplayName("نام")]
        [Display(Name = "نام")]
        public string Name { get; set; }

        [DisplayName("نام خانوادگی")]
        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "نام خانوادگی را وارد کنید")]
        public string Family { get; set; }

        [DisplayName("عنوان نمایشی")]
        [Display(Name = "عنوان نمایشی")]
        //[Required(ErrorMessage = "عنوان نمایشی را وارد کنید")]
        public string DramaticTitle { get; set; }

        [DisplayName("نام پدر")]
        [Display(Name = "نام پدر")]
        public string FatherName { get; set; }

        [DisplayName("کد ملی")]
        [Display(Name = "کد ملی")]
        public string NationalCode { get; set; }

        [DisplayName("ملیت")]
        [Display(Name = "ملیت")]
        public string Nationality { get; set; }

        [DisplayName("ایمیل")]
        [Display(Name = "ایمیل")]
        //[Required(ErrorMessage = "ایمیل را وارد کنید")]
        [EmailAddress(ErrorMessage="ایمیل معتبر وارد کنید")]
        public string Email { get; set; }

        [DisplayName("شماره شناسنامه")]
        [Display(Name = "شماره شناسنامه")]
        public string RegNo { get; set; }

        [DisplayName("محل  صدور")]
        [Display(Name = "محل صدور")]
        public string RegPlace { get; set; }

        [DisplayName("سمت")]
        [Display(Name = "سمت")]
        public string PositionStr { get; set; }

        [DisplayName("جنسیت")]
        [Display(Name = "جنسیت")]
        [Required(ErrorMessage = "جنسیت را انتخاب کنید")]
        public int Sex { get; set; }

        public virtual CustomerGroupViewModel CustomerGroup { get; set; }
        
        [DisplayName("گروه مشتری")]
        [Display(Name = "گروه مشتری")]
        public int? CustomerGroupID { get; set; }
        public virtual LegalNaturalTypeViewModel SalesAgent { get; set; }
        
        [DisplayName("واسط فروش")]
        [Display(Name = "واسط فروش")]
        public int? SalesAgentID { get; set; }
        
        public virtual ProviderViewModel Provider { get; set; }
        
        [DisplayName("نوع تامین کننده")]
        [Display(Name = "نوع تامین کننده")]
        public int? ProviderID { get; set; }

        [DisplayName("واسط های فروش")]
        [Display(Name = "واسط های فروش")]
        public string SalesAgentIDs { get; set; }


        [DisplayName("سازمان")]
        [Display(Name = "سازمان")]
        public int? OrganizationID { get; set; }

        [DisplayName("سمت سازمانی")]
        [Display(Name = "سمت سازمانی")]
        public int? OrganizationRoleID { get; set; }

        public PersonAdditionalInfoViewModel PersonAdditionalInfo { get; set; }
        public NaturalPersonWorkHistoryViewModel NaturalPersonWorkHistory { get; set; }

        public virtual ICollection<LegalNaturalTypeViewModel> LegalNaturalTypes { get; set; }


    }

    
}
