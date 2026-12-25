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
    public class SettlementsDeductionDealsBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<SettlementsDeductionDeals> Select(int PersonnelID, int Year, int Month)
        {
            List<SettlementsDeductionDeals> records = unitofwork.SettlementsDeductionDealsRepository
                .Get(q => q.PersonnelID == PersonnelID && q.Year == Year && q.Month == Month).ToList();
            return records;
        }

        public SettlementsDeductionDeals Select(int ID)
        {
            SettlementsDeductionDeals records = unitofwork.SettlementsDeductionDealsRepository.Get(q => q.ID == ID).First();
            return records;
        }

        public Response Insert(SettlementsDeductionDeals entity, int UserID)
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

                if (unitofwork.SettlementsDeductionDealsRepository.Any(q => q.DeducationDealID == entity.DeducationDealID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این کسورات توافقی برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }

                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SettlementsDeductionDealsRepository.Insert(entity);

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

        public Response Update(SettlementsDeductionDeals entity, int UserID)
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

                if (unitofwork.SettlementsDeductionDealsRepository.Any(q => q.ID != entity.ID && q.DeducationDealID == entity.DeducationDealID && q.Year == entity.Year && q.Month == entity.Month && q.PersonnelID == entity.PersonnelID))
                {
                    return new Response() { Code = -5, Message = "این کسورات توافقی برای این پرسنل و ماه و سال قبلا ثبت شده است", MessageType = MessageType.Error };
                }

                var obj = unitofwork.SettlementsDeductionDealsRepository.Get(q => q.ID == entity.ID).First();
                entity.CreateDate = obj.CreateDate;
                entity.CreateUserID = obj.CreateUserID;

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.SettlementsDeductionDealsRepository.Update(entity);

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
                unitofwork.SettlementsDeductionDealsRepository.Delete(ID);
                var entity = unitofwork.SettlementsDeductionDealsRepository.GetByID(ID);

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

        public Response Update_AccountingDocStatus(int ID, int UserID)
        {
            Response response = new Response();
            try
            {
                var entity = unitofwork.SettlementsDeductionDealsRepository.Get(q => q.ID == ID).First();
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                entity.AccountingDocStatus = true;
                unitofwork.SettlementsDeductionDealsRepository.Update(entity);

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

    }
}
