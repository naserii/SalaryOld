using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    /// <summary>
    /// اطلاعات سندهای ثبت شده از روی بارنامه فاکتور فروش و فاکتور خرید
    /// </summary>
    public class AccountingDocInfo
    {
        /// <summary>
        /// شناسه
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// شناسه موجودیتی که از روی آن سند زده شده 
        /// </summary>
        public int SourceEntityId { get; set; }
        /// <summary>
        /// نوع موجودیتی که از روی آن سند زده شده
        /// </summary>
        public int SourceEntityType { get; set; }
        /// <summary>
        /// نوع سند
        /// </summary>
        public int DocType { get; set; }
        /// <summary>
        /// شناسه سند در سیستم حسابداری
        /// </summary>
        public int DocId { get; set; }
        /// <summary>
        /// زمان ثبت سند
        /// </summary>
        public DateTime CreateDate { get; set; }
        /// <summary>
        /// کاربر ثبت کننده سند
        /// </summary>
        public int UserId { get; set; }
    }
}
