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
    public class EmploymentSentenceBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<EmploymentSentence> Select()
        {
            List<EmploymentSentence> records = unitofwork.EmploymentSentenceRepository.Get().ToList();
            records.ForEach(q => q.DateStr = Hico.Common.DateConvert.ShowDate(q.Date));
            return records;

        }

        public EmploymentSentence Select(int ID)
        {
            EmploymentSentence record = unitofwork.EmploymentSentenceRepository.GetByID(ID);
            int y;
            int m;
            int d;
            Hico.Common.DateConvert.GregorianToJalali(record.Date, out y, out m, out d);
            record.DateStr = y.ToString("0000") + "/" + m.ToString("00") + "/" + d.ToString("00");
            return record;
        }

        public EmploymentSentence Select(int LegalFactorID , int HairTypeID)
        {
            EmploymentSentence record = unitofwork.EmploymentSentenceRepository.Get(q => q.LegalFactorID == LegalFactorID && q.HairTypeID == HairTypeID)
                .OrderByDescending(q => q.Date).First();
            return record;
        }

        public Response Insert(EmploymentSentence entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.EmploymentSentenceRepository.Get(q => q.HairTypeID == entity.HairTypeID).Any(q => q.Date == entity.Date && q.LegalFactorID == entity.LegalFactorID))
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    unitofwork.EmploymentSentenceRepository.Insert(entity);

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

        public Response Update(EmploymentSentence entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.EmploymentSentenceRepository.Get(q => q.HairTypeID == entity.HairTypeID && q.ID != entity.ID).Any(q => q.Date == entity.Date && q.LegalFactorID == entity.LegalFactorID))
                {

                    var obj = unitofwork.EmploymentSentenceRepository.Get(q => q.ID == entity.ID).First();

                    entity.CreateDate = obj.CreateDate;
                    entity.CreateUserID = obj.CreateUserID;

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.EmploymentSentenceRepository.Update(entity);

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
                unitofwork.EmploymentSentenceRepository.Delete(ID);
                var entity = unitofwork.EmploymentSentenceRepository.GetByID(ID);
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

        public bool IsCalculatable(int Year, int Month, int PersonnelID, int LegalFactorID)
        {
            StaffingRullingBL sr_helper = new StaffingRullingBL();
            StaffingRulling sr = sr_helper.SelectByPersonnelID(PersonnelID);

            EmploymentSentence es = unitofwork.EmploymentSentenceRepository.Get(q => q.HairTypeID == sr.HairTypeID && q.LegalFactorID == LegalFactorID).OrderByDescending(q => q.Date).First();

            if (es.NatureID == (int)StaticData.EmploymentSentenceNature.Calculatable)
                return true;
            else
                return false;

        }

        public long Calculate(int Year, int Month, int PersonnelID, int LegalFactorID)
        {
            long res = 0;

            StaffingRullingBL sr_helper = new StaffingRullingBL();
            StaffingRulling sr = sr_helper.SelectByPersonnelID(PersonnelID);

            EmploymentSentence es = unitofwork.EmploymentSentenceRepository.Get(q => q.HairTypeID == sr.HairTypeID && q.LegalFactorID == LegalFactorID).OrderByDescending(q => q.Date).First();

            string Code = Calculator.RenderCode(Year, Month, PersonnelID, es.Formula);

            res = Calculator.Calculate(Code);

            return res;
        }

    }
}
