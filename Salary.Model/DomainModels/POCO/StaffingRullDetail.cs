using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("جزییات حکم کارگزینی")]
    public class StaffingRullDetail
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("رابط حکم کارگزینی")]
        [Display(Name = "رابط حکم کارگزینی")]
        public virtual StaffingRulling StaffingRulling { get; set; }
        [DisplayName("شناسه حکم کارگزینی")]
        [Display(Name = "شناسه حکم کارگزینی")]
        public int StaffingRullingID { get; set; }
        /// <summary>
        /// شناسه عامل حكمي
        /// </summary>
        [DisplayName("رابط عامل حکمی")]
        [Display(Name = "رابط عامل حکمی")]
        public virtual RulingFactor RulingFactor { get; set; }

        [DisplayName("عامل حکمی")]
        [Display(Name = "عامل حکمی")]
        [Required(ErrorMessage = "عامل حکمی را انتخاب کنید")]
        public int RulingFactorID { get; set; }
        /// <summary>
        /// مبلغ
        /// </summary>
        [DisplayName("مبلغ")]
        [Display(Name = "مبلغ")]
        [Required(ErrorMessage = "مبلغ را وارد کنید")]
        public long Amount { get; set; }
    }
}
