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
    public class SalaryCalculationsTaxBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public SalaryCalculationsTax Select(int PersonnelID, int Year, int Month)
        {
            SalaryCalculationsTax records = unitofwork.SalaryCalculationsTaxRepository
                .Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).First();
            return records;
        }

        public bool Exist(int PersonnelID, int Year, int Month)
        {
            return unitofwork.SalaryCalculationsTaxRepository.Any(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month);
        }

        public SalaryCalculationsTax TaxCalculations(SalaryCalculationsTax entity)
        {
            if (unitofwork.PersonnelOptionRepository.Any(q => q.PersonnelID == entity.PersonnelID))
            {
                PersonnelOption PersonnelOption = unitofwork.PersonnelOptionRepository.Get(q => q.PersonnelID == entity.PersonnelID).First();

                if (PersonnelOption.IsTaxable)
                {
                    try
                    {


                        //ماه جاری
                        //مستمر نقدی مشمول مالیات
                        long A = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID &&
                            q.ContinutyID == 1 && q.LegalFactor.CashItemID == 1 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        //از اول امسال به غیر از ماه جاری و ماه اول هم 0
                        //مستمر نقدی مشمول مالیات
                        long B = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month != entity.Month && q.Month != 1 && q.PersonnelID == entity.PersonnelID &&
                            q.ContinutyID == 1 && q.LegalFactor.CashItemID == 1 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        //ماه جاری
                        //مستمر غیر نقدی مشمول مالیات
                        long C1 = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID &&
                            q.ContinutyID == 1 && q.LegalFactor.CashItemID == 2 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        //با توجه به تنظیمات پرسنل صفر - 0.2*A برای استفاده از مسکن بدون اثاثه - 0.25*A برای استفاده از مسکن با اثاثه
                        long C2 = 0;
                        if (PersonnelOption.Housing == 1) //استفاده از مسکن سازمان با اثاثه
                        {
                            C2 = (long)(A * 2.25);
                        }
                        else //استفاده از مسکن سازمان بدون اثاثه
                        {
                            C2 = (long)(A * 2.20);
                        }

                        //با توجه به تنظیمات پرسنل صفر -0.05 * A برای استفاده از خودرو بدون راننده -0.1 * A برای استفاده از خودرو با راننده
                        long C3 = 0;
                        if (PersonnelOption.UseCar == 1) //استفاده از خودرو سازمان با راننده
                        {
                            C3 = (long)(A * 2.10);

                        }
                        else //استفاده از خودرو سازمان بدون راننده
                        {
                            C3 = (long)(A * 2.05);
                        }

                        long C = C1 + C2 + C3;
                        //از اول امسال به غیر از ماه جاری و ماه اول هم 0
                        //مستمر غیر نقدی مشمول مالیات
                        long D1 = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month != entity.Month && q.Month != 1 && q.PersonnelID == entity.PersonnelID &&
                            q.ContinutyID == 1 && q.LegalFactor.CashItemID == 2 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        long D2 = 0;
                        if (PersonnelOption.Housing == 1) //استفاده از مسکن سازمان با اثاثه
                        {
                            D2 = (long)(B * 2.25);
                        }
                        else //استفاده از مسکن سازمان بدون اثاثه
                        {
                            D2 = (long)(B * 2.20);
                        }

                        long D3 = 0;
                        if (PersonnelOption.UseCar == 1) //استفاده از خودرو سازمان با راننده
                        {
                            D3 = (long)(B * 2.10);

                        }
                        else //استفاده از خودرو سازمان بدون راننده
                        {
                            D3 = (long)(B * 2.05);
                        }

                        long D = D1 + D2 + D3;

                        //ماه جاری
                        //غیر مستمر نقدی مشمول مالیات
                        long E = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID
                            && q.ContinutyID == 2 && q.LegalFactor.CashItemID == 1 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        //از اول امسال به غیر از ماه جاری و ماه اول هم 0
                        //غیر مستمر نقدی مشمول مالیات
                        long F = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month != entity.Month && q.Month != 1 && q.PersonnelID == entity.PersonnelID
                            && q.ContinutyID == 2 && q.LegalFactor.CashItemID == 1 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        //ماه جاری
                        //غیر مستمر غیر نقدی مشمول مالیات
                        long G = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID
                            && q.ContinutyID == 2 && q.LegalFactor.CashItemID == 2 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        //از اول امسال به غیر از ماه جاری و ماه اول هم 0
                        //غیر مستمر غیر نقدی مشمول مالیات
                        long H = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.Month != entity.Month && q.Month != 1 && q.PersonnelID == entity.PersonnelID
                            && q.ContinutyID == 2 && q.LegalFactor.CashItemID == 2 && q.LegalFactor.IsTaxable == true).Sum(q => q.Price);

                        //تعداد محاسبه حقوق در سال جاری
                        long X = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == entity.Year && q.PersonnelID == entity.PersonnelID).Count();

                        //y1 = 3
                        //y2 = 12 - 4 => y2 = 8
                        //y = 8 + 3 => y = 11
                        long Y1 = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.PersonnelID == entity.PersonnelID).Count();
                        long Y2 = 12 - entity.Month;
                        long Y = Y1 + Y2;

                        TaxExemption TaxExemption = unitofwork.TaxExemptionRepository.Get().OrderByDescending(q => q.Date).First();
                        TaxExemptionDetail TaxExemptionDetail = unitofwork.TaxExemptionDetailRepository.Get(q => q.IsFirst == true && q.TaxExemptionID == TaxExemption.ID).First();

                        long Z1 = TaxExemptionDetail.SalariesTo;
                        long Z2 = TaxExemptionDetail.AnnualSalary;

                        long Z = Z2; //TaxExemptionDetail.SalariesTo * 12;

                        long I = ((A + B) * Y) / X;
                        long J = ((C + D) * Y) / X;
                        long K = F + E;
                        long L = G + H;
                        long M = J - (2 * Z);
                        long N = K + L;

                        long O = 0;
                        if (M > 0) O = I + M;
                        else O = I;

                        long P = O + N;
                        long Q = FunctionA(P);

                        long R = 0;
                        if (Q != 0) R = FunctionA(O);

                        long S = (X * R) / Y;

                        long T = 0;
                        if ((Q - R) > 0) T = Q - R;

                        long V = unitofwork.SalaryCalculationsTaxRepository.Get(q => q.Year == entity.Year && q.Month != entity.Month && q.Month != 1 && q.PersonnelID == entity.PersonnelID).Sum(q => q.TotalTaxPrice);

                        long U = S + T;
                        long W = U - V;

                        entity.Car = C2;
                        entity.House = C3;

                        entity.CashContinuousSalary = A;
                        entity.CashNonContinuousSalary = E;

                        entity.NonCashContinuousSalary = C;
                        entity.NonCashNonContinuousSalary = G;

                        entity.TotalTaxPrice = W;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return entity;
        }

        public long FunctionA(long Number)
        {
            long res = 0;

            TaxExemption TaxExemption = unitofwork.TaxExemptionRepository.Get().OrderByDescending(q => q.Date).First();
            List<TaxExemptionDetail> lst_TaxExemptionDetail = unitofwork.TaxExemptionDetailRepository.Get(q => q.TaxExemptionID == TaxExemption.ID).ToList();
            foreach (var item in lst_TaxExemptionDetail)
            {
                if (Number > item.SalariesTo)
                    continue;

                if (Number <= item.SalariesTo)
                    res += (long)((Number - item.SalariesFrom) * decimal.Divide(item.Rate, 100));
                else
                    res += (long)((item.SalariesTo - item.SalariesFrom) * decimal.Divide(item.Rate, 100));
            }

            return res;
        }

        public Response Insert(SalaryCalculationsTax entity, int UserID)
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
                unitofwork.SalaryCalculationsTaxRepository.Insert(entity);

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

        public Response Update(SalaryCalculationsTax entity, int UserID)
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

                var obj = unitofwork.SalaryCalculationsTaxRepository.Get(q => q.ID == entity.ID).First();
                entity.CreateDate = obj.CreateDate;
                entity.CreateUserID = obj.CreateUserID;

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SalaryCalculationsTaxRepository.Update(entity);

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
                unitofwork.SalaryCalculationsTaxRepository.Delete(ID);
                var entity = unitofwork.SalaryCalculationsTaxRepository.GetByID(ID);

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
