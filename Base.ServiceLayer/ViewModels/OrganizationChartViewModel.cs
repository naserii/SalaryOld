using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.ServiceLayer.ViewModels
{
    public class OrganizationChartViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("عنوان واحد سازمانی")]
        [Display(Name = "عنوان واحد سازمانی")]
        [Required(ErrorMessage = "عنوان واحد سازمانی را وارد نمایید")]
        public string Title { get; set; }

        [DisplayName("شناسه والد")]
        [Display(Name = "شناسه والد")]
        public int? ParentID { get; set; }

        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int UserID { get; set; }

        [DisplayName("تاریخ ثبت")]
        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; }

        [DisplayName("شرکت")]
        [Display(Name = "شرکت")]
        public virtual CompanyViewModel Company { get; set; }

        [DisplayName("شرکت")]
        [Display(Name = "شرکت")]
        public int CompanyID { get; set; }
    }
}
