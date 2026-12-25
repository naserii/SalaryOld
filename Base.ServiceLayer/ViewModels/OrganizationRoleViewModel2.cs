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
    public class OrganizationRoleViewModel2
    {

        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("عنوان سمت")]
        [Display(Name = "عنوان سمت")]
        [Required(ErrorMessage = "عنوان سمت را وارد کنید")]
        public string RoleTitle { get; set; }


        [DisplayName("واحد سازمانی")]
        [Display(Name = "واحد سازمانی")]
        [Required(ErrorMessage = "واحد سازمانی را انتخاب کنید")]
        public int OrganizationChartID { get; set; }
        public virtual OrganizationChartViewModel OrganizationChart { get; set; }

        [DisplayName("سازمان")]
        [Display(Name = "سازمان")]
        [Required(ErrorMessage = "سازمان را انتخاب کنید")]
        public int CompanyID { get; set; }
        public virtual CompanyViewModel Company { get; set; }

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

    }
}
