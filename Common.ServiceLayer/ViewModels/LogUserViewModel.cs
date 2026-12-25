using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ServiceLayer.ViewModels
{
    public class LogUserViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public long Id { get; set; }

        [DisplayName("عملیات")]
        [Display(Name = "عملیات")]
        public string State { get; set; }

        [DisplayName("نام جدول")]
        [Display(Name = "نام جدول")]
        public string TableName { get; set; }


        [DisplayName("نام جدول")]
        [Display(Name = "نام جدول")]
        public string TableNameFA { get; set; }

        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public string RecordId { get; set; }

        [DisplayName("نام ستون")]
        [Display(Name = "نام ستون")]
        public string ColumnName { get; set; }

        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        public string ColumnNameFA { get; set; }

        [DisplayName("مقدار جدید")]
        [Display(Name = "مقدار جدید")]
        public string NewValue { get; set; }

        [DisplayName("مقدار اصلی")]
        [Display(Name = "مقدار اصلی")]
        public string OriginalValue { get; set; }

        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        public string UserId { get; set; }

        [DisplayName("تاریخ")]
        [Display(Name = "تاریخ")]
        public System.DateTime CreateDate { get; set; }
    }
}
