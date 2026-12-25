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
    public class SettlementsLeavesBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<SettlementsLeaves> Select(int PersonnelID, int Year, int Month)
        {
            List<SettlementsLeaves> records = unitofwork.SettlementsLeavesRepository
                .Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).ToList();
            return records;
        }

        public Response Insert(SettlementsLeaves entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.SettlementsRepository.Any(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    SettlementsBL SettlementsBL = new SettlementsBL();
                    SettlementsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
                }

                Settlements Settlement = unitofwork.SettlementsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID).First();
                if (Settlement.IsConfirm)
                {
                    return new Response() { Code = -5, Message = "امکان ثبت بعد از تایید تسویه حساب وجود ندارد", MessageType = MessageType.Error };
                }

                if (unitofwork.SettlementsLeavesRepository.Any(q => q.LegalFactorID == entity.LegalFactorID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این عامل حقوقی برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }

                StaffingRulling sr = unitofwork.StaffingRullingRepository.Get(q => q.PersonnelID == entity.PersonnelID).OrderByDescending(q => q.EffectiveDate).First();
                LeaveCalculationSettings lcs = unitofwork.LeaveCalculationSettingsRepository.Get(q => q.LegalFactorID == entity.LegalFactorID && q.HairTypeID == sr.HairTypeID).OrderByDescending(q => q.Date).First();
                entity.LeaveCalculationSettingsID = lcs.ID;

                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SettlementsLeavesRepository.Insert(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Added);
                    response = response.GetResponse(MessageType.Success);

                    SettlementsBL SettlementsBL = new SettlementsBL();
                    SettlementsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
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

        public Response Update(SettlementsLeaves entity, int UserID)
        {
            Response response = new Response();
            try
            {

                if (!unitofwork.SettlementsRepository.Any(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    SettlementsBL SettlementsBL = new SettlementsBL();
                    SettlementsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
                }

                Settlements Settlement = unitofwork.SettlementsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID).First();
                if (Settlement.IsConfirm)
                {
                    return new Response() { Code = -5, Message = "امکان ویرایش بعد از تایید تسویه حساب وجود ندارد", MessageType = MessageType.Error };
                }

                if (unitofwork.SettlementsLeavesRepository.Any(q => q.ID != entity.ID && q.LegalFactorID == entity.LegalFactorID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این عامل حقوقی برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }

                StaffingRulling sr = unitofwork.StaffingRullingRepository.Get(q => q.PersonnelID == entity.PersonnelID).OrderByDescending(q => q.EffectiveDate).First();
                LeaveCalculationSettings lcs = unitofwork.LeaveCalculationSettingsRepository.Get(q => q.LegalFactorID == entity.LegalFactorID && q.HairTypeID == sr.HairTypeID).OrderByDescending(q => q.Date).First();
                entity.LeaveCalculationSettingsID = lcs.ID;

                var obj = unitofwork.SettlementsLeavesRepository.Get(q => q.ID == entity.ID).First();
                entity.CreateDate = obj.CreateDate;
                entity.CreateUserID = obj.CreateUserID;

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SettlementsLeavesRepository.Update(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
                    response = response.GetResponse(MessageType.Success);

                    SettlementsBL SettlementsBL = new SettlementsBL();
                    SettlementsBL.Insert(entity.Year, entity.Month, entity.PersonnelID, UserID);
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
                unitofwork.SettlementsLeavesRepository.Delete(ID);
                var entity = unitofwork.SettlementsLeavesRepository.GetByID(ID);

                Settlements Settlement = unitofwork.SettlementsRepository.Get(q => q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID).First();
                if (Settlement.IsConfirm)
                {
                    return new Response() { Code = -5, Message = "امکان حذف بعد از تایید تسویه حساب وجود ندارد", MessageType = MessageType.Error };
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
