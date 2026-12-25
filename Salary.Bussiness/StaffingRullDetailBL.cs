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
    public class StaffingRullDetailBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<StaffingRullDetail> Select(int StaffingRullingID)
        {
            List<StaffingRullDetail> records = unitofwork.StaffingRullDetailRepository.Get().Where(q => q.StaffingRullingID == StaffingRullingID).ToList();
            return records;
        }

        public List<StaffingRullDetail> Select()
        {
            List<StaffingRullDetail> records = unitofwork.StaffingRullDetailRepository.Get().ToList();
            return records;
        }

        public Response Insert(StaffingRullDetail entity, int UserID, int StaffingRullingID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.StaffingRullDetailRepository.Get().Any(q => q.StaffingRullingID == entity.StaffingRullingID && q.RulingFactorID == entity.RulingFactorID))
                {
                    entity.StaffingRullingID = StaffingRullingID;
                    unitofwork.StaffingRullDetailRepository.Insert(entity);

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
                    response = new Response() { Code = -5, Message = "عامل حکمی تکراری میباشد", MessageType = MessageType.Error };
                }



            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(StaffingRullDetail entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.StaffingRullDetailRepository.Get().Any(q => q.ID != entity.ID && q.StaffingRullingID == entity.StaffingRullingID && q.RulingFactorID == entity.RulingFactorID))
                {
                    unitofwork.StaffingRullDetailRepository.Update(entity);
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
                    response = new Response() { Code = -5, Message = "عامل حکمی تکراری میباشد", MessageType = MessageType.Error };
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
                unitofwork.StaffingRullDetailRepository.Delete(ID);
                var entity = unitofwork.StaffingRullDetailRepository.GetByID(ID);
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
