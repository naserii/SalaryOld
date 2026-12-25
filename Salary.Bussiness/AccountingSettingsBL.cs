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
    public class AccountingSettingsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public AccountingSettings Select()
        {
            AccountingSettings record = unitofwork.AccountingSettingsRepository.Get().First();
            return record;
        }

        public Response Update(AccountingSettings entity, int UserID)
        {
            Response response = new Response();
            try
            {
                unitofwork.AccountingSettingsRepository.Update(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                    response = response.GetResponse(MessageType.Success);
                }
                else
                    response = response.GetResponse(res);

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            return response;
        }

    }
}
