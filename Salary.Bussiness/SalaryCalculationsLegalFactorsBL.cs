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
    public class SalaryCalculationsLegalFactorsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<SalaryCalculationsLegalFactors> Select(int ContinutyID, int PersonnelID, int Year, int Month)
        {
            List<SalaryCalculationsLegalFactors> records = unitofwork.SalaryCalculationsLegalFactorsRepository
                .Get(q => q.ContinutyID == ContinutyID && q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).ToList();
            return records;
        }

        public List<SalaryCalculationsLegalFactors> Select(int PersonnelID, int Year, int Month)
        {
            List<SalaryCalculationsLegalFactors> records = unitofwork.SalaryCalculationsLegalFactorsRepository
                .Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).ToList();
            return records;
        }

        public Response Insert(SalaryCalculationsLegalFactors entity, int UserID)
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

                if (unitofwork.SalaryCalculationsLegalFactorsRepository.Any(q => q.LegalFactorID == entity.LegalFactorID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این عامل حقوقی برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }

                StaffingRulling sr = unitofwork.StaffingRullingRepository.Get(q => q.PersonnelID == entity.PersonnelID).OrderByDescending(q => q.EffectiveDate).First();
                EmploymentSentence es = unitofwork.EmploymentSentenceRepository.Get(q => q.LegalFactorID == entity.LegalFactorID && q.HairTypeID == sr.HairTypeID).OrderByDescending(q => q.Date).First();
                entity.EmploymentSentenceID = es.ID;
                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SalaryCalculationsLegalFactorsRepository.Insert(entity);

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

        public Response Update(SalaryCalculationsLegalFactors entity, int UserID)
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

                if (unitofwork.SalaryCalculationsLegalFactorsRepository.Any(q => q.ID != entity.ID && q.LegalFactorID == entity.LegalFactorID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این عامل حقوقی برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }

                StaffingRulling sr = unitofwork.StaffingRullingRepository.Get(q => q.PersonnelID == entity.PersonnelID).OrderByDescending(q => q.EffectiveDate).First();
                EmploymentSentence es = unitofwork.EmploymentSentenceRepository.Get(q => q.LegalFactorID == entity.LegalFactorID && q.HairTypeID == sr.HairTypeID).OrderByDescending(q => q.Date).First();
                entity.EmploymentSentenceID = es.ID;

                var obj = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.ID == entity.ID).First();
                entity.CreateDate = obj.CreateDate;
                entity.CreateUserID = obj.CreateUserID;

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SalaryCalculationsLegalFactorsRepository.Update(entity);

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
                unitofwork.SalaryCalculationsLegalFactorsRepository.Delete(ID);
                var entity = unitofwork.SalaryCalculationsLegalFactorsRepository.GetByID(ID);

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
