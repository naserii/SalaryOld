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
    public class SettlementsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<Settlements> Select()
        {
            List<Settlements> records = unitofwork.SettlementsRepository.Get().ToList();

            int y, m, d;
            foreach (var item in records)
            {
                if (item.ConfirmDate == null) continue;
                Hico.Common.DateConvert.GregorianToJalali(item.ConfirmDate.Value, out y, out m, out d);
                item.ConfirmDateStr = y.ToString("0000") + "/" + m.ToString("00") + "/" + d.ToString("00");
            }
                        
            return records;
        }

        public Settlements Select(int ID)
        {
            try
            {
                Settlements record = unitofwork.SettlementsRepository.Get(q => q.ID == ID).First();
                return record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public Settlements Select(int PersonnelID, int Year, int Month)
        {
            try
            {
                Settlements record = unitofwork.SettlementsRepository.Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).First();
                return record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public bool HasSettlement(int PersonnelID, int Year, int Month)
        {
            try
            {
                return unitofwork.SettlementsRepository.Any(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Settlements SelectLast(int PersonnelID, out bool IsFirst)
        {
            if (unitofwork.SettlementsRepository.Any(q => q.PersonnelID == PersonnelID))
            {
                Settlements record = unitofwork.SettlementsRepository.Get(q => q.PersonnelID == PersonnelID)
                    .OrderByDescending(q => q.Year).ThenByDescending(q => q.Month).First();
                IsFirst = false;
                return record;
            }

            IsFirst = true;
            return null;
        }

        public Response CanInsertOrUpdateItem(int Year, int Month, int PersonnelID)
        {
            Response response = new Response();
            try
            {
                if (unitofwork.SettlementsRepository.Any(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID))
                {
                    //Update
                    var entity = unitofwork.SettlementsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();
                    if (entity.IsConfirm)
                    {
                        //Can Not Update
                        response = new Response() { Code = -5, Message = "امکان ثبت ایتم بعد از تایید تسویه حساب وجود ندارد", MessageType = MessageType.Error };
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
            Settlements entity = new Settlements();
            try
            {
                if (unitofwork.SettlementsRepository.Any(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID))
                {
                    //Update
                    entity = unitofwork.SettlementsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();
                    if (entity.IsConfirm)
                    {
                        //Can Not Update
                        response = new Response() { Code = -5, Message = "امکان تسویه مجدد برای این ماه از این سال وجود ندارد", MessageType = MessageType.Error };
                    }
                    else
                    {
                        //Can Update
                        if (unitofwork.PersonnelLeavesRepository.Any(q => q.Month == Month && q.Year == Year && q.PersonnelID == PersonnelID))
                        {
                            PersonnelLeaves pl = unitofwork.PersonnelLeavesRepository.Get(q => q.Month == Month && q.Year == Year && q.PersonnelID == PersonnelID).First();
                            entity.QuestLeaveDay = pl.QuestLeaveDay;
                            entity.QuestLeaveHour = pl.QuestLeaveHour;
                            entity.QuestLeaveMin = pl.QuestLeaveMin;
                        }

                        long TotalSalaryPriceIncludeTax = 0;
                        entity.TaxPrice = CalculateTax(Year, Month, PersonnelID, out TotalSalaryPriceIncludeTax);
                        entity.TotalSalaryPriceIncludeTax = TotalSalaryPriceIncludeTax;

                        entity.PeymentsPayable = CalculatePeymentsPayable(Year, Month, PersonnelID);
                        entity.PeymentsDeduction = CalculatePeymentsDeduction(Year, Month, PersonnelID);

                        if (entity.PeymentsDeduction > entity.PeymentsPayable)
                        {
                            entity.PeymentsDeduction = entity.PeymentsDeduction - entity.PeymentsPayable;
                            entity.PeymentsPayable = 0;
                        }
                        else if (entity.PeymentsDeduction < entity.PeymentsPayable)
                        {
                            entity.PeymentsPayable = entity.PeymentsPayable - entity.PeymentsDeduction;
                            entity.PeymentsDeduction = 0;
                        }
                        else
                        {
                            entity.PeymentsPayable = 0;
                            entity.PeymentsDeduction = 0;
                        }


                        entity.Deduction = CalculateDeductions(Year, Month, PersonnelID) + entity.PeymentsDeduction + entity.TaxPrice;
                        entity.Payable = CalculatePayables(Year, Month, PersonnelID) + entity.PeymentsPayable;
                        entity.NetPayable = entity.Payable - entity.Deduction;

                        entity.LastUpdateDate = DateTime.Now;
                        entity.LastUpdateUserID = UserID;

                        unitofwork.SettlementsRepository.Update(entity);
                        int res = unitofwork.Save(UserID.ToString());
                        if (res >= 1)
                        {
                            DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                            entity = unitofwork.SettlementsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();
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
                    entity = new Settlements();

                    entity.PersonnelID = PersonnelID;
                    entity.Year = Year;
                    entity.Month = Month;

                    entity.QuestLeaveDay = 0;
                    entity.QuestLeaveHour = 0;
                    entity.QuestLeaveMin = 0;

                    if (unitofwork.PersonnelLeavesRepository.Any(q => q.Month == Month && q.Year == Year && q.PersonnelID == PersonnelID))
                    {
                        PersonnelLeaves pl = unitofwork.PersonnelLeavesRepository.Get(q => q.Month == Month && q.Year == Year && q.PersonnelID == PersonnelID).First();
                        entity.QuestLeaveDay = pl.QuestLeaveDay;
                        entity.QuestLeaveHour = pl.QuestLeaveHour;
                        entity.QuestLeaveMin = pl.QuestLeaveMin;
                    }

                    long TotalSalaryPriceIncludeTax = 0;
                    entity.TaxPrice = CalculateTax(Year, Month, PersonnelID, out TotalSalaryPriceIncludeTax);
                    entity.TotalSalaryPriceIncludeTax = TotalSalaryPriceIncludeTax;


                    entity.PeymentsPayable = CalculatePeymentsPayable(Year, Month, PersonnelID);
                    entity.PeymentsDeduction = CalculatePeymentsDeduction(Year, Month, PersonnelID);

                    if (entity.PeymentsDeduction > entity.PeymentsPayable)
                    {
                        entity.PeymentsDeduction = entity.PeymentsDeduction - entity.PeymentsPayable;
                        entity.PeymentsPayable = 0;
                    }
                    else if (entity.PeymentsDeduction < entity.PeymentsPayable)
                    {
                        entity.PeymentsPayable = entity.PeymentsPayable - entity.PeymentsDeduction;
                        entity.PeymentsDeduction = 0;
                    }
                    else
                    {
                        entity.PeymentsPayable = 0;
                        entity.PeymentsDeduction = 0;
                    }

                    entity.Deduction = 0 + entity.PeymentsDeduction + entity.TaxPrice;
                    entity.Payable = 0 + entity.PeymentsPayable;
                    entity.NetPayable = entity.Payable - entity.Deduction;

                    entity.IsConfirm = false;
                    entity.ConfirmDate = null;
                    entity.ConfirmUserID = null;

                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.SettlementsRepository.Insert(entity);
                    int res = unitofwork.Save(UserID.ToString());
                    if (res >= 1)
                    {
                        DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                        entity = unitofwork.SettlementsRepository.Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).First();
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
                var entity = unitofwork.SettlementsRepository.Get(q => q.ID == ID).First();
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                entity.AccountingDocStatus = true;
                unitofwork.SettlementsRepository.Update(entity);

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

        public Response Confirm(int ID, DateTime ConfirmDate, bool IsConfirm, int UserID)
        {
            Response response = new Response();
            try
            {
                if(ConfirmDate < DateTime.Now.Date)
                {
                    return new Response() { Code = -5, Message = "تاریخ تایید باید از امروز بزرگتر باشد" , MessageType = MessageType.Error };
                }

                var entity = unitofwork.SettlementsRepository.GetByID(ID);

                entity.IsConfirm = IsConfirm;
                entity.ConfirmDate = ConfirmDate;
                entity.ConfirmUserID = UserID;

                unitofwork.SettlementsRepository.Update(entity);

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
                var entity = unitofwork.SettlementsRepository.GetByID(ID);

                if (unitofwork.SettlementsRepository.Any(q => q.ID == ID && q.IsConfirm == true))
                {
                    return new Response { Code = -5, Message = "امکان حذف تسویه حساب بعد تایید وجود ندارد", MessageType = MessageType.Error };
                }

                unitofwork.SettlementsRepository.Delete(ID);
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

        public long CalculateDeductions(int Year, int Month, int PersonnelID)
        {
            long sum = 0;



            return sum;
        }

        public long CalculatePayables(int Year, int Month, int PersonnelID)
        {
            long sum = 0;

            //جمع عوامل مرخصی 
            List<SettlementsLeaves> lst1 = unitofwork.SettlementsLeavesRepository
                .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID).ToList();
            foreach (var item in lst1)
            {
                sum += item.Price;
            }

            //جمع عوامل عیدی
            List<SettlementsLegalFactors> lst2 = unitofwork.SettlementsLegalFactorsRepository
                .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID && q.TypeID == 2).ToList();
            foreach (var item in lst2)
            {
                sum += item.Price;
            }

            //جمع عوامل سنوات
            List<SettlementsLegalFactors> lst3 = unitofwork.SettlementsLegalFactorsRepository
                .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID && q.TypeID == 3).ToList();
            foreach (var item in lst3)
            {
                sum += item.Price;
            }


            return sum;
        }

        public long CalculatePeymentsPayable(int Year, int Month, int PersonnelID)
        {
            long sum = 0;
            bool IsFirst;
            Settlements LastSettlement = SelectLast(PersonnelID, out IsFirst);
            if (LastSettlement == null && IsFirst)
            {
                sum += unitofwork.SalaryCalculationsRepository
                    .Get(q => q.PersonnelID == PersonnelID)
                    .ToList().Sum(q => q.PeymentsPayable);
            }
            else
            {
                //Loop For Others
                sum = 0;
                bool Loop = true;
                while (Loop)
                {
                    int y = LastSettlement.Year;
                    int m = LastSettlement.Month + 1;

                    sum += unitofwork.SalaryCalculationsRepository
                        .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID)
                        .ToList().Sum(q => q.PeymentsPayable);

                    m++;
                    if (m == 13)
                    {
                        m = 1;
                        y++;
                    }

                    if (m > Month)
                    {
                        if (y == Year)
                        {
                            Loop = false;
                            break;
                        }
                    }

                    if (y > Year)
                    {
                        Loop = false;
                        break;
                    }
                }
            }

            return sum;
        }

        public long CalculatePeymentsDeduction(int Year, int Month, int PersonnelID)
        {
            //جمه کسر ها
            long sum = 0;
            bool IsFirst;
            Settlements LastSettlement = SelectLast(PersonnelID, out IsFirst);
            if (LastSettlement == null && IsFirst)
            {
                sum += unitofwork.SalaryCalculationsRepository
                    .Get(q => q.PersonnelID == PersonnelID)
                    .ToList().Sum(q => q.PeymentsDeduction);
            }
            else
            {
                //Loop For Others
                sum = 0;
                bool Loop = true;
                while (Loop)
                {
                    int y = LastSettlement.Year;
                    int m = LastSettlement.Month + 1;

                    sum += unitofwork.SalaryCalculationsRepository
                        .Get(q => q.Year == Year && q.Month == Month && q.PersonnelID == PersonnelID)
                        .ToList().Sum(q => q.PeymentsDeduction);

                    m++;
                    if (m == 13)
                    {
                        m = 1;
                        y++;
                    }

                    if (m > Month)
                    {
                        if (y == Year)
                        {
                            Loop = false;
                            break;
                        }
                    }

                    if (y > Year)
                    {
                        Loop = false;
                        break;
                    }
                }
            }

            return sum;
        }

        public long CalculateTax(int Year, int Month, int PersonnelID, out long TotalSalaryPriceIncludeTax)
        {
            long TaxPrice = 0;
            TotalSalaryPriceIncludeTax = 0;

            if (unitofwork.PersonnelOptionRepository.Any(q => q.PersonnelID == PersonnelID))
            {
                PersonnelOption PersonnelOption = unitofwork.PersonnelOptionRepository.Get(q => q.PersonnelID == PersonnelID).First();

                if (PersonnelOption.IsTaxable)
                {
                    try
                    {
                        long A = 0;
                        //جمع مقادیر A از اولین محاسبه حقوق در سال جاری تا پایان ماه جاری
                        //که حتما صفر میشود چون A همیشه صفر است
                        long B = 0;
                        long C = 0;
                        //جمع مقادیرفیلد C در محاسبه مالیات حقوق  تا پایان ماه جاری
                        //که حتما صفر میشود چون C همیشه صفر است
                        long D = 0;
                        //E = مبلغ محاسبه شده به عنوان عیدی در تسویه ماه جاری ( عواملی که مشمول مالیات است)
                        long E = unitofwork.SettlementsLegalFactorsRepository.Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month && q.TypeID == 2).Sum(q => q.Price);
                        //F = جمع مقادیر E در محاسبه حقوق از اولین محاسبه حقوق در سال جاری تا پایان ماه جاری
                        long F = unitofwork.SettlementsLegalFactorsRepository.Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.TypeID == 2).Sum(q => q.Price);
                        long G = 0;
                        //H = جمع مقادیر G  در محاسبه حقوق از اولین محاسبه حقوق در سال جاری تا پایان ماه جاری 
                        //که حتما صفر میشود چون G همیشه صفر است
                        long H = 0;
                        //X = شماره ماه جاری. تعداد محاسبه حقوق در سال جاری -مثلا شخصی در اردیبهشت وارد سازمانی بشود، شماره تیرماه 3 است
                        long X = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.Year == Year && q.PersonnelID == PersonnelID).Count();
                        //Y = تعداد ماه حضور از تاریخ استخدام تا پایان سال. تعداد محاسبه حقوق ممکن برای شخص تا پایان سال جاری. برای مثال بالا 11 است.
                        //y1 = 3
                        //y2 = 12 - 4 => y2 = 8
                        //y = 8 + 3 => y = 11
                        long Y1 = unitofwork.SalaryCalculationsLegalFactorsRepository.Get(q => q.PersonnelID == PersonnelID).Count();
                        long Y2 = 12 - Month;
                        long Y = Y1 + Y2;

                        TaxExemption TaxExemption = unitofwork.TaxExemptionRepository.Get().OrderByDescending(q => q.Date).First();
                        TaxExemptionDetail TaxExemptionDetail = unitofwork.TaxExemptionDetailRepository.Get(q => q.IsFirst == true && q.TaxExemptionID == TaxExemption.ID).First();

                        //Z1 = معافیت مالیاتی ماهانه. مقدار فیلد "حقوق ماهیانه تا" در نخستین ردیف در تعریف جداول مالیاتی در آخرین تاریخ ثبت شده
                        long Z1 = TaxExemptionDetail.SalariesTo;
                        //Z2 = معافیت مالیاتی سالانه. مقدار فیلد "حقوق سالیانه تا" در نخستین ردیف در تعریف جداول مالیاتی در آخرین تاریخ ثبت شده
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

                        long V = unitofwork.SettlementsRepository.Get(q => q.Year == Year && q.Month != Month && q.Month != 1 && q.PersonnelID == PersonnelID).Sum(q => q.TaxPrice);

                        long U = S + T;
                        long W = U - V;

                        TotalSalaryPriceIncludeTax = E;
                        TaxPrice = W;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return TaxPrice;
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


    }
}
