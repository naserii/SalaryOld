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
    public class LeaveCalculationSettingsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<LeaveCalculationSettings> Select()
        {
            List<LeaveCalculationSettings> records = unitofwork.LeaveCalculationSettingsRepository.Get().ToList();
            records.ForEach(q => q.DateStr = Hico.Common.DateConvert.ShowDate(q.Date));
            return records;
        }

        public LeaveCalculationSettings Select(int ID)
        {
            LeaveCalculationSettings record = unitofwork.LeaveCalculationSettingsRepository.GetByID(ID);
            record.DateStr = Hico.Common.DateConvert.ShowDate(record.Date);
            return record;
        }

        public LeaveCalculationSettings Select(int LegalFactorID , int HairTypeID)
        {
            LeaveCalculationSettings record = unitofwork.LeaveCalculationSettingsRepository.Get(q => q.LegalFactorID == LegalFactorID && q.HairTypeID == HairTypeID).First();
            return record;
        }

        public Response Insert(LeaveCalculationSettings entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.LeaveCalculationSettingsRepository.Get(q => q.HairTypeID == entity.HairTypeID).Any(q => q.Date == entity.Date && q.LegalFactorID == entity.LegalFactorID))
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    unitofwork.LeaveCalculationSettingsRepository.Insert(entity);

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
                    response = new Response() { Code = -5, Message = "با ازای نوع استخدام عامل حقوقی و تاریخ اجرا میبایست یکتا باشد", MessageType = MessageType.Error };
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }

        public Response Update(LeaveCalculationSettings entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.LeaveCalculationSettingsRepository.Get(q => q.HairTypeID == entity.HairTypeID && q.ID != entity.ID).Any(q => q.Date == entity.Date && q.LegalFactorID == entity.LegalFactorID))
                {
                    var obj = unitofwork.LeaveCalculationSettingsRepository.Get(q => q.ID == entity.ID).First();

                    entity.CreateDate = obj.CreateDate;
                    entity.CreateUserID = obj.CreateUserID;

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.LeaveCalculationSettingsRepository.Update(entity);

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
                    response = new Response() { Code = -5, Message = "با ازای نوع استخدام عامل حقوقی و تاریخ اجرا میبایست یکتا باشد", MessageType = MessageType.Error };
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
                unitofwork.LeaveCalculationSettingsRepository.Delete(ID);
                var entity = unitofwork.LeaveCalculationSettingsRepository.GetByID(ID);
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

        public long Calculate(int Year, int Month, int PersonnelID, int LegalFactorID)
        {
            long res = 0;

            StaffingRullingBL sr_helper = new StaffingRullingBL();
            StaffingRulling sr = sr_helper.SelectByPersonnelID(PersonnelID);

            LeaveCalculationSettings lcs = unitofwork.LeaveCalculationSettingsRepository.Get(q => q.HairTypeID == sr.HairTypeID && q.LegalFactorID == LegalFactorID).OrderByDescending(q => q.Date).First();

            string Code = Calculator.RenderCode(Year, Month, PersonnelID, lcs.Formula);

            res = Calculator.Calculate(Code);

            return res;
        }
    }
}
