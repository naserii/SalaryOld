using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.ServiceLayer.ViewModels
{
    public class PermissionViewModel
    {
        public int ID { get; set; }
        public int ObjectType { get; set; }
        public int? ObjectID { get; set; }
        public string ObjectKey { get; set; }
        public int? UserID { get; set; }
        /// <summary>
        /// دسترسی دارد یا نه؟
        /// </summary>
        public bool Permitted { get; set; }
    }
}
