using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    public class TypeManagement
    {
        /// <summary>
        /// شناسه
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// مقدار نوع
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// عنوان نوع
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// جدول مربوطه
        /// </summary>
        public string RelatedTable { get; set; }
    }
}
