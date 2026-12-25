using Salary.Model;
using Salary.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Salary.Bussiness
{
    public class SecurityObjectsBL
    {
        private UnitOfWork unitOfWork = new UnitOfWork();
        public List<SecurityObjects> Select()
        {
            List<SecurityObjects> records = unitOfWork.SecurityObjectsRepository.Get().ToList();
            return records;
        }

        public SecurityObjects Select(string Controller, string Action , string SystemIDs)
        {
            SecurityObjects records = unitOfWork.SecurityObjectsRepository
                .Get(q => q.Controller == Controller && q.Action == Action && SystemIDs.Contains(q.System)).ToList()[0];
            return records;
        }
        
        
    }
}
