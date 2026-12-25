using Messages;
using Salary.Model;
using Salary.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Bussiness
{
    public class AccountingDocInfoBL
    {
        private UnitOfWork unitOfWork = new UnitOfWork();
        public Response Insert(List<AccountingDocInfo> entity, string UserID)
        {
            Response response = new Response();
            try
            {
                unitOfWork.AccountingDocInfoRepository.Insert(entity);

                if (unitOfWork.Save(UserID) >= 1)
                {
                    response = response.GetResponse(MessageType.Success);
                }
                else
                {
                    response = response.GetResponse(MessageType.Error);
                }
            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            

            return response;
        }
    }
}
