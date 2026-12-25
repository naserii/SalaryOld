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
    public class StaffingRullingBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<StaffingRulling> Select()
        {
            List<StaffingRulling> records = unitofwork.StaffingRullingRepository.Get().ToList();
            return records;
        }
        public StaffingRulling Select(int ID)
        {
            StaffingRulling records = unitofwork.StaffingRullingRepository.GetByID(ID);
            return records;
        }

        public StaffingRulling SelectByPersonnelID(int PersonnelID)
        {
            StaffingRulling records = unitofwork.StaffingRullingRepository.Get(q => q.PersonnelID == PersonnelID).OrderByDescending(q => q.EffectiveDate).First();
            return records;
        }

        public Response Insert(StaffingRulling entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (entity.RegisterDate <= DateTime.Now.Date)
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.StaffingRullingRepository.Insert(entity);

                    int res = unitofwork.Save(UserID.ToString());
                    if (res >= 1)
                    {
                        DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Added);
                        response = response.GetResponse(MessageType.Success);
                    }
                    else
                        response = response.GetResponse(res);
                }
                else
                {
                    response = new Response() { Code = -5, Message = "تاریخ ثبت میبایست از امروز به قبل باشد", MessageType = MessageType.Error };
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(StaffingRulling entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (entity.RegisterDate <= DateTime.Now.Date)
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.StaffingRullingRepository.Update(entity);

                    int res = unitofwork.Save(UserID.ToString());
                    if (res >= 1)
                    {
                        DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                        response = response.GetResponse(MessageType.Success);
                    }
                    else
                        response = response.GetResponse(res);
                }
                else
                {
                    response = new Response() { Code = -5, Message = "تاریخ ثبت میبایست از امروز به قبل باشد", MessageType = MessageType.Error };
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }

        public Response Delete(int ID, int UserID)
        {
            Response response = new Response();
            try
            {
                unitofwork.StaffingRullingRepository.Delete(ID);
                var entity = unitofwork.StaffingRullingRepository.GetByID(ID);
                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Deleted);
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
