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

    public class LeaveSettingBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<LeaveSetting> Select()
        {
            List<LeaveSetting> records = unitofwork.LeaveSettingRepository.Get().ToList();
            return records;

        }
        public Response Update(LeaveSetting entity, int UserID)
        {

            Response response = new Response();
            try
            {
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.LeaveSettingRepository.Update(entity);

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
