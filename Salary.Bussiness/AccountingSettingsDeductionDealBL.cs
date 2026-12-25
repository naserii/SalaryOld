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
    public class AccountingSettingsDeductionDealBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<AccountingSettingsDeductionDeal> Select()
        {
            List<AccountingSettingsDeductionDeal> records = unitofwork.AccountingSettingsDeductionDealRepository.Get().ToList();
            return records;
        }

        public AccountingSettingsDeductionDeal Select(int DeducationDealTypeID)
        {
            AccountingSettingsDeductionDeal records = unitofwork.AccountingSettingsDeductionDealRepository.Get(q => q.DeducationDealTypeID == DeducationDealTypeID).First();
            return records;
        }

        public Response Insert(AccountingSettingsDeductionDeal entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.AccountingSettingsDeductionDealRepository.Any(q => q.DeducationDealTypeID == entity.DeducationDealTypeID))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.AccountingSettingsDeductionDealRepository.Insert(entity);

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
                    response = new Response { Code = -5, Message = "برای این نوع کسورات قبلا حساب معین انتخاب شده است", MessageType = MessageType.Error };
                }


            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            return response;
        }

        public Response Update(AccountingSettingsDeductionDeal entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.AccountingSettingsDeductionDealRepository.Any(q => q.ID != entity.ID && q.DeducationDealTypeID == entity.DeducationDealTypeID))
                {

                    var self = unitofwork.AccountingSettingsDeductionDealRepository.Get(q => q.ID == entity.ID).First();

                    entity.CreateDate = self.CreateDate;
                    entity.CreateUserID = self.CreateUserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;

                    unitofwork.AccountingSettingsDeductionDealRepository.Update(entity);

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
                    response = new Response { Code = -5, Message = "برای این نوع کسورات قبلا حساب معین انتخاب شده است", MessageType = MessageType.Error };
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
                unitofwork.AccountingSettingsDeductionDealRepository.Delete(ID);
                var entity = unitofwork.AccountingSettingsDeductionDealRepository.GetByID(ID);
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
