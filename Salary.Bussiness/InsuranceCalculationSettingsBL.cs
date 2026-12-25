using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Messages;
using Salary.Model;
using Salary.Repository;

namespace Salary.Bussiness
{
    public class InsuranceCalculationSettingsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<InsuranceCalculationSettings> Select()
        {
            List<InsuranceCalculationSettings> records = unitofwork.InsuranceCalculationSettingsRepository.Get().ToList();
            records.ForEach(q => q.DateStr = Hico.Common.DateConvert.ShowDate(q.Date));
            return records;
        }

        public InsuranceCalculationSettings Select(int ID)
        {
            InsuranceCalculationSettings record = unitofwork.InsuranceCalculationSettingsRepository.GetByID(ID);
            record.DateStr = Hico.Common.DateConvert.ShowDate(record.Date);
            return record;
        }

        public Response Insert(InsuranceCalculationSettings entity, int UserID)
        {
            Response response = new Response();
            try
            {

                if (!unitofwork.InsuranceCalculationSettingsRepository.Get(q => q.HairTypeID == entity.HairTypeID).Any(q => q.Date == entity.Date))
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    unitofwork.InsuranceCalculationSettingsRepository.Insert(entity);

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
                    response = new Response() { Code = -5, Message = "با ازای نوع استخدام تاریخ اجرا میبایست یکتا باشد", MessageType = MessageType.Error };
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }

        public Response Update(InsuranceCalculationSettings entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.InsuranceCalculationSettingsRepository.Get(q => q.HairTypeID == entity.HairTypeID && q.ID != entity.ID).Any(q => q.Date == entity.Date))
                {
                    var obj = unitofwork.InsuranceCalculationSettingsRepository.Get(q => q.ID == entity.ID).First();

                    entity.CreateDate = obj.CreateDate;
                    entity.CreateUserID = obj.CreateUserID;

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.InsuranceCalculationSettingsRepository.Update(entity);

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
                    response = new Response() { Code = -5, Message = "با ازای نوع استخدام تاریخ اجرا میبایست یکتا باشد", MessageType = MessageType.Error };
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
                unitofwork.InsuranceCalculationSettingsRepository.Delete(ID);
                var entity = unitofwork.InsuranceCalculationSettingsRepository.GetByID(ID);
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

        public long Calculate(int Year, int Month, int PersonnelID)
        {
            long res = 0;

            StaffingRullingBL sr_helper = new StaffingRullingBL();
            StaffingRulling sr = sr_helper.SelectByPersonnelID(PersonnelID);

            InsuranceCalculationSettings ins = unitofwork.InsuranceCalculationSettingsRepository.Get(q => q.HairTypeID == sr.HairTypeID).OrderByDescending(q => q.Date).First();

            string Code = Calculator.RenderCode(Year, Month, PersonnelID, ins.Formula);

            res = Calculator.Calculate(Code);

            return res;
        }

    }
}
