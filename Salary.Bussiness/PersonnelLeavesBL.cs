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
    public class PersonnelLeavesBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<PersonnelLeaves> Select(int PersonnelID, int Year)
        {
            List<PersonnelLeaves> records = unitofwork.PersonnelLeavesRepository.Get(q => q.PersonnelID == PersonnelID && q.Year == Year).OrderBy(q => q.Month).ToList();
            return records;
        }

        public PersonnelLeaves SelectLast(int PersonnelID)
        {
            PersonnelLeaves records = unitofwork.PersonnelLeavesRepository.Get(q => q.PersonnelID == PersonnelID).OrderBy(q => q.Year).ThenBy(q => q.Month).Last();
            return records;
        }

        public Response Insert(PersonnelLeaves entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.PersonnelLeavesRepository.Any(q => q.PersonnelID == entity.PersonnelID && q.Month == entity.Month && q.Year == entity.Year))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.PersonnelLeavesRepository.Insert(entity);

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
                    response = new Response { Code = -5, Message = "در این ماه و سال برای این پرسنل ثبت مرخصی شده است", MessageType = MessageType.Error };
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(PersonnelLeaves entity, int UserID)
        {

            Response response = new Response();
            try
            {
                if (unitofwork.SalaryCalculationsRepository.Any(q => q.PersonnelID == entity.PersonnelID && q.Month == entity.Month && q.Year == entity.Year))
                {
                    return new Response { Code = -5, Message = "در این ماه و سال برای این پرسنل محاسبه حقوق انجام شده است", MessageType = MessageType.Error };
                }

                if (unitofwork.PersonnelLeavesRepository.Any(q => q.ID != entity.ID && q.PersonnelID == entity.PersonnelID && q.Month == entity.Month && q.Year == entity.Year))
                {
                    return new Response { Code = -5, Message = "در این ماه و سال برای این پرسنل ثبت مرخصی شده است", MessageType = MessageType.Error };
                }

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;

                var self = unitofwork.PersonnelLeavesRepository.Get(q => q.ID == entity.ID).First();
                entity.CreateDate = self.CreateDate;
                entity.CreateUserID = self.CreateUserID;

                entity.PersonnelID = self.PersonnelID;
                entity.Year = self.Year;
                entity.Month = self.Month;

                unitofwork.PersonnelLeavesRepository.Update(entity);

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

        public Response Delete(int ID, int UserID)
        {
            Response response = new Response();
            try
            {
                var entity = unitofwork.PersonnelLeavesRepository.GetByID(ID);

                if (unitofwork.SalaryCalculationsRepository.Any(q => q.PersonnelID == entity.PersonnelID && q.Month == entity.Month && q.Year == entity.Year))
                {
                    return new Response { Code = -5, Message = "در این ماه و سال برای این پرسنل محاسبه حقوق انجام شده است", MessageType = MessageType.Error };
                }

                unitofwork.PersonnelLeavesRepository.Delete(ID);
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
