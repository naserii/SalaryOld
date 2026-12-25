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
    public class SalaryCalculationsDeductionDealsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<SalaryCalculationsDeductionDeals> Select(int PersonnelID, int Year, int Month)
        {
            List<SalaryCalculationsDeductionDeals> records = unitofwork.SalaryCalculationsDeductionDealsRepository
                .Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).ToList();
            return records;
        }

        public List<SalaryCalculationsDeductionDeals> SelectByDeducationDealID(int DeducationDealID)
        {
            List<SalaryCalculationsDeductionDeals> records = unitofwork.SalaryCalculationsDeductionDealsRepository.Get(q => q.DeducationDealID == DeducationDealID).ToList();
            return records;
        }

        public List<SalaryCalculationsDeductionDeals> Select(int PersonnelID)
        {
            List<SalaryCalculationsDeductionDeals> records = unitofwork.SalaryCalculationsDeductionDealsRepository.Get(q => q.PersonnelID == PersonnelID).ToList();
            return records;
        }

        public Response Insert(SalaryCalculationsDeductionDeals entity, int UserID)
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

                if (unitofwork.SalaryCalculationsDeductionDealsRepository.Any(q => q.DeducationDealDetailID == entity.DeducationDealDetailID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این شماره قسط برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }


                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SalaryCalculationsDeductionDealsRepository.Insert(entity);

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

        public Response Update(SalaryCalculationsDeductionDeals entity, int UserID)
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

                if (unitofwork.SalaryCalculationsDeductionDealsRepository.Any(q => q.ID != entity.ID && q.DeducationDealDetailID == entity.DeducationDealDetailID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این شماره قسط برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }

                var obj = unitofwork.SalaryCalculationsDeductionDealsRepository.Get(q => q.ID == entity.ID).First();
                entity.CreateDate = obj.CreateDate;
                entity.CreateUserID = obj.CreateUserID;

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SalaryCalculationsDeductionDealsRepository.Update(entity);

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
                unitofwork.SalaryCalculationsDeductionDealsRepository.Delete(ID);
                var entity = unitofwork.SalaryCalculationsDeductionDealsRepository.GetByID(ID);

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
