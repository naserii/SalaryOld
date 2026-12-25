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
    public class SalaryCalculationsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<SalaryCalculations> Select()
        {
            List<SalaryCalculations> records = unitofwork.SalaryCalculationsRepository.Get().ToList();
            int y, m, d;
            foreach (var item in records)
            {
                if (item.ConfirmDate == null) continue;
                Hico.Common.DateConvert.GregorianToJalali(item.ConfirmDate.Value, out y, out m, out d);
                item.ConfirmDateStr = y.ToString("0000") + "/" + m.ToString("00") + "/" + d.ToString("00");
            }
            return records;
        }

        public SalaryCalculations Select(int ID)
        {
            SalaryCalculations records = unitofwork.SalaryCalculationsRepository.Get(q => q.ID == ID).First();
            return records;
        }

        public SalaryCalculations Select(int PersonnelID, int Year, int Month)
        {
            SalaryCalculations records = unitofwork.SalaryCalculationsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();
            return records;
        }

        public Response CanInsertOrUpdateItem(int Year, int Month, int PersonnelID)
        {
            Response response = new Response();
            try
            {
                if (unitofwork.SalaryCalculationsRepository.Any(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID))
                {
                    //Update
                    var entity = unitofwork.SalaryCalculationsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();
                    if (entity.IsConfirm)
                    {
                        //Can Not Update
                        response = new Response() { Code = -5, Message = "امکان ثبت ایتم بعد از تایید محاسبه حقوق وجود ندارد", MessageType = MessageType.Error };
                    }
                    else
                    {
                        response = new Response() { Code = 1, Message = "امکان ثبت ایتم وجود دارد", MessageType = MessageType.Success };
                    }
                }
                else
                {
                    response = new Response() { Code = 1, Message = "امکان ثبت ایتم وجود دارد", MessageType = MessageType.Success };
                }
            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            return response;
        }

        public Response Insert(int Year, int Month, int PersonnelID, int UserID)
        {
            Response response = new Response();
            SalaryCalculations entity = new SalaryCalculations();
            try
            {
                if (unitofwork.SalaryCalculationsRepository.Any(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID))
                {
                    //Update
                    entity = unitofwork.SalaryCalculationsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();
                    if (entity.IsConfirm)
                    {
                        //Can Not Update
                        response = new Response() { Code = -5, Message = "امکان محاسبه مجدد حقوق برای این ماه از این سال وجود ندارد", MessageType = MessageType.Error };
                    }
                    else
                    {
                        //Can Update
                        entity.Deduction = CalculateDeductions(Year, Month, PersonnelID) + entity.PeymentsDeduction;
                        entity.Payable = CalculatePayables(Year, Month, PersonnelID) + entity.PeymentsPayable;
                        entity.NetPayable = entity.Payable - entity.Deduction;

                        entity.LastUpdateDate = DateTime.Now;
                        entity.LastUpdateUserID = UserID;

                        unitofwork.SalaryCalculationsRepository.Update(entity);
                        int res = unitofwork.Save(UserID.ToString());
                        if (res >= 1)
                        {
                            DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                            response = response.GetResponse(MessageType.Success);
                        }
                        else
                        {
                            response = response.GetResponse(res);
                        }
                    }
                }
                else
                {
                    //Insert 
                    entity = new SalaryCalculations();

                    entity.PersonnelID = PersonnelID;
                    entity.Year = Year;
                    entity.Month = Month;

                    entity.PeymentsDeduction = 0;
                    entity.PeymentsPayable = 0;

                    entity.Deduction = CalculateDeductions(Year, Month, PersonnelID) + entity.PeymentsDeduction;
                    entity.Payable = CalculatePayables(Year, Month, PersonnelID) + entity.PeymentsPayable;
                    entity.NetPayable = entity.Payable - entity.Deduction;

                    entity.IsConfirm = false;
                    entity.ConfirmDate = null;
                    entity.ConfirmUserID = null;

                    entity.AccountingDocStatus = false;

                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.SalaryCalculationsRepository.Insert(entity);
                    int res = unitofwork.Save(UserID.ToString());
                    if (res >= 1)
                    {
                        DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                        response = response.GetResponse(MessageType.Success);
                    }
                    else
                    {
                        response = response.GetResponse(res);
                    }
                }
            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            return response;
        }

        public Response Update_Peyments(int Year, int Month, int PersonnelID, long PeymentsDeduction, long PeymentsPayable, int UserID)
        {
            Response response = new Response();
            try
            {
                SalaryCalculations entity = new SalaryCalculations();
                entity = unitofwork.SalaryCalculationsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();

                if (entity.IsConfirm)
                {
                    return new Response() { Code = -5, Message = "امکان محاسبه مجدد حقوق برای این ماه از این سال وجود ندارد", MessageType = MessageType.Error };
                }
                else
                {
                    entity.PeymentsDeduction = PeymentsDeduction;
                    entity.PeymentsPayable = PeymentsPayable;

                    entity.Deduction = CalculateDeductions(Year, Month, PersonnelID) + entity.PeymentsDeduction;
                    entity.Payable = CalculatePayables(Year, Month, PersonnelID) + entity.PeymentsPayable;
                    entity.NetPayable = entity.Payable - entity.Deduction;

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.SalaryCalculationsRepository.Update(entity);
                    int res = unitofwork.Save(UserID.ToString());
                    if (res >= 1)
                    {
                        DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                        response = response.GetResponse(MessageType.Success);
                    }
                    else
                    {
                        response = response.GetResponse(res);
                    }
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            return response;
        }

        public Response Update_AccountingDocStatus(int ID, int UserID)
        {
            Response response = new Response();
            try
            {
                var entity = unitofwork.SalaryCalculationsRepository.Get(q => q.ID == ID).First();
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                entity.AccountingDocStatus = true;
                unitofwork.SalaryCalculationsRepository.Update(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                    response = response.GetResponse(MessageType.Success);
                }
                else
                {
                    response = response.GetResponse(res);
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
                var entity = unitofwork.SalaryCalculationsRepository.GetByID(ID);

                if (unitofwork.SalaryCalculationsRepository.Any(q => q.ID == ID && q.IsConfirm == true))
                {
                    return new Response { Code = -5, Message = "امکان حذف محاسبه حقوق بعد تایید وجود ندارد", MessageType = MessageType.Error };
                }

                unitofwork.SalaryCalculationsRepository.Delete(ID);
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

        public Response Confirm(int ID, DateTime ConfirmDate, bool IsConfirm, int UserID)
        {
            Response response = new Response();
            try
            {
                if (ConfirmDate < DateTime.Now.Date)
                {
                    return new Response() { Code = -5, Message = "تاریخ تایید باید از امروز بزرگتر باشد", MessageType = MessageType.Error };
                }

                var entity = unitofwork.SalaryCalculationsRepository.GetByID(ID);

                entity.IsConfirm = IsConfirm;
                entity.ConfirmDate = ConfirmDate;
                entity.ConfirmUserID = UserID;

                unitofwork.SalaryCalculationsRepository.Update(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                    response = response.GetResponse(MessageType.Success);
                }
                else
                {
                    response = response.GetResponse(res);
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            return response;
        }

        public long CalculateDeductions(int Year, int Month, int PersonnelID)
        {
            long sum = 0;

            //جمع مالیات ها
            List<SalaryCalculationsTax> lst1 = unitofwork.SalaryCalculationsTaxRepository
                .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).ToList();
            foreach (var item in lst1)
            {
                sum += item.TotalTaxPrice;
            }

            //جمع بیمه
            List<SalaryCalculationsInsurance> lst2 = unitofwork.SalaryCalculationsInsuranceRepository
                .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).ToList();
            foreach (var item in lst2)
            {
                sum += item.PersonnelShareInsurancePrice;
            }

            //جمه کسورات توافقی
            List<SalaryCalculationsDeductionDeals> lst3 = unitofwork.SalaryCalculationsDeductionDealsRepository
                .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).ToList();
            foreach (var item in lst3)
            {
                sum += item.Price;
            }

            return sum;
        }

        public long CalculatePayables(int Year, int Month, int PersonnelID)
        {
            long sum = 0;

            //جمع عوامل مستمر 
            //جمع عوامل غیر مستمر
            List<SalaryCalculationsLegalFactors> lst1 = unitofwork.SalaryCalculationsLegalFactorsRepository
                .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).ToList();
            
             sum += lst1.Sum(q => q.Price);
           
            return sum;
        }

    }
}
