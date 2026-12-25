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
    public class TaxExemptionDetailBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<TaxExemptionDetail> Select(int TaxExemptionID)
        {
            List<TaxExemptionDetail> records = unitofwork.TaxExemptionDetailRepository.Get().Where(q => q.TaxExemptionID == TaxExemptionID).ToList();
            return records;
        }

        public List<TaxExemptionDetail> Select()
        {
            List<TaxExemptionDetail> records = unitofwork.TaxExemptionDetailRepository.Get().ToList();
            return records;
        }

        public Response Insert(TaxExemptionDetail entity, int UserID, int TaxExemptionID)
        {
            Response response = new Response();
            try
            {

                if (unitofwork.TaxExemptionDetailRepository.Get().Any(q => q.TaxExemptionID == TaxExemptionID))
                {
                    TaxExemptionDetail tx = unitofwork.TaxExemptionDetailRepository.Get().First(q => q.IsFirst == true);
                    int RN = unitofwork.TaxExemptionDetailRepository.Get().Max(q => q.RowNumber);
                    TaxExemptionDetail tx2 = unitofwork.TaxExemptionDetailRepository.Get().First(q => q.RowNumber == RN);
                    entity.IsFirst = false;
                    entity.SalariesFrom = tx2.SalariesTo + 1;
                    entity.AnnualSalary = entity.SalariesTo * 12;
                    entity.SalaryAfterExemp = entity.AnnualSalary - tx.AnnualSalary;
                    entity.AnnualTax = (entity.SalaryAfterExemp * entity.Rate) / 100;
                    entity.MonthlyTax = entity.AnnualTax / 12;
                    entity.RowNumber = RN + 1;

                }
                else
                {
                    entity.IsFirst = true;
                    entity.SalariesFrom = 1;
                    entity.AnnualSalary = entity.SalariesTo * 12;
                    entity.SalaryAfterExemp = 0;
                    entity.Rate = 0;
                    entity.AnnualTax = 0;
                    entity.MonthlyTax = 0;
                    entity.RowNumber = 1;
                }
                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;

                entity.TaxExemptionID = TaxExemptionID;
                if (entity.SalariesTo > entity.SalariesFrom)
                {
                    unitofwork.TaxExemptionDetailRepository.Insert(entity);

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
                    response = new Response { Code = -5, Message = "فیلد حقوق ماهیانه تا میبایست بزرگتر از حقوق ماهیانه از باشد", MessageType = MessageType.Error };
                }



            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(TaxExemptionDetail entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (entity.SalariesTo > entity.SalariesFrom)
                {
                    if (entity.IsFirst == true)
                    {
                        entity.AnnualSalary = entity.SalariesTo * 12;
                        entity.SalaryAfterExemp = 0;
                        entity.Rate = 0;
                        entity.AnnualTax = 0;
                        entity.MonthlyTax = 0;
                    }
                    else
                    {
                        TaxExemptionDetail tx = unitofwork.TaxExemptionDetailRepository.Get().First(q => q.IsFirst == true);
                        entity.AnnualSalary = entity.SalariesTo * 12;
                        entity.SalaryAfterExemp = entity.AnnualSalary - tx.AnnualSalary;
                        entity.AnnualTax = (entity.SalaryAfterExemp * entity.Rate) / 100;
                        entity.MonthlyTax = entity.AnnualTax / 12;

                    }
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.TaxExemptionDetailRepository.Update(entity);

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
                    response = new Response { Code = -5, Message = "فیلد حقوق ماهیانه تا میبایست بزرگتر از حقوق ماهیانه از باشد", MessageType = MessageType.Error };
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
                if (ID == unitofwork.TaxExemptionDetailRepository.Get().Max(q => q.ID))
                {
                    unitofwork.TaxExemptionDetailRepository.Delete(ID);
                    var entity = unitofwork.TaxExemptionDetailRepository.GetByID(ID);
                    int res = unitofwork.Save(UserID.ToString());
                    if (res >= 1)
                    {
                        DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Deleted);
                        response = response.GetResponse(MessageType.Success);
                    }
                    else
                        response = response.GetResponse(res);
                }
                else
                {
                    response = new Response { Code = -5, Message = "امکان پاک کردن از آخرین فیلد وجود دارد", MessageType = MessageType.Error };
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
