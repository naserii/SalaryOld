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
    public class SalaryCalculationsInsuranceBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public SalaryCalculationsInsurance Select(int PersonnelID, int Year, int Month)
        {
            SalaryCalculationsInsurance records = unitofwork.SalaryCalculationsInsuranceRepository
                .Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).First();
            return records;
        }

        public bool Exist(int PersonnelID, int Year, int Month)
        {
            return unitofwork.SalaryCalculationsInsuranceRepository.Any(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month);
        }

        public Response Insert(SalaryCalculationsInsurance entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.SalaryCalculationsRepository.Any(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    SalaryCalculationsBL SalaryCalculationsBL = new SalaryCalculationsBL();
                    SalaryCalculationsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
                }

                SalaryCalculations SalaryCalculation = unitofwork.SalaryCalculationsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID).First();
                if (SalaryCalculation.IsConfirm)
                {
                    return new Response() { Code = -5, Message = "امکان ثبت بعد از تایید محاسبه حقوق وجود ندارد", MessageType = MessageType.Error };
                }

                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SalaryCalculationsInsuranceRepository.Insert(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Added);
                    response = response.GetResponse(MessageType.Success);

                    SalaryCalculationsBL SalaryCalculationsBL = new SalaryCalculationsBL();
                    SalaryCalculationsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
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

        public Response Update(SalaryCalculationsInsurance entity, int UserID)
        {
            Response response = new Response();
            try
            {

                if (!unitofwork.SalaryCalculationsRepository.Any(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    SalaryCalculationsBL SalaryCalculationsBL = new SalaryCalculationsBL();
                    SalaryCalculationsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
                }

                SalaryCalculations SalaryCalculation = unitofwork.SalaryCalculationsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID).First();
                if (SalaryCalculation.IsConfirm)
                {
                    return new Response() { Code = -5, Message = "امکان ویرایش بعد از تایید محاسبه حقوق وجود ندارد", MessageType = MessageType.Error };
                }

                var obj = unitofwork.SalaryCalculationsInsuranceRepository.Get(q => q.ID == entity.ID).First();
                entity.CreateDate = obj.CreateDate;
                entity.CreateUserID = obj.CreateUserID;

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SalaryCalculationsInsuranceRepository.Update(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                    response = response.GetResponse(MessageType.Success);

                    SalaryCalculationsBL SalaryCalculationsBL = new SalaryCalculationsBL();
                    SalaryCalculationsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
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
                unitofwork.SalaryCalculationsInsuranceRepository.Delete(ID);
                var entity = unitofwork.SalaryCalculationsInsuranceRepository.GetByID(ID);

                SalaryCalculations SalaryCalculation = unitofwork.SalaryCalculationsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID).First();
                if (SalaryCalculation.IsConfirm)
                {
                    return new Response() { Code = -5, Message = "امکان حذف بعد از تایید محاسبه حقوق وجود ندارد", MessageType = MessageType.Error };
                }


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
