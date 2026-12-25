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
    public class AccountingSettingsLegalFactorBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<AccountingSettingsLegalFactor> Select()
        {
            List<AccountingSettingsLegalFactor> records = unitofwork.AccountingSettingsLegalFactorRepository.Get().ToList();
            return records;
        }

        public Response Insert(AccountingSettingsLegalFactor entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.AccountingSettingsLegalFactorRepository.Any(q => q.LegalFactorID == entity.LegalFactorID))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.AccountingSettingsLegalFactorRepository.Insert(entity);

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
                    response = new Response { Code = -5, Message = "برای این عامل حقوقی قبلا حساب معین انتخاب شده است", MessageType = MessageType.Error };
                }


            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            return response;
        }

        public Response Update(AccountingSettingsLegalFactor entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.AccountingSettingsLegalFactorRepository.Any(q => q.ID != entity.ID && q.LegalFactorID == entity.LegalFactorID))
                {

                    var self = unitofwork.AccountingSettingsLegalFactorRepository.Get(q => q.ID == entity.ID).First();

                    entity.CreateDate = self.CreateDate;
                    entity.CreateUserID = self.CreateUserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.AccountingSettingsLegalFactorRepository.Update(entity);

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
                    response = new Response { Code = -5, Message = "برای این عامل حقوقی قبلا حساب معین انتخاب شده است", MessageType = MessageType.Error };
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
                unitofwork.AccountingSettingsLegalFactorRepository.Delete(ID);
                var entity = unitofwork.AccountingSettingsLegalFactorRepository.Get(q => q.ID == ID).First();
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
