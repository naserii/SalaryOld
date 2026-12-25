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
    public class DeducationDealDetailBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<DeducationDealDetail> Select(int DeducationDealID)
        {
            List<DeducationDealDetail> records = unitofwork.DeducationDealDetailRepository.Get().Where(q => q.DeducationDealID == DeducationDealID).ToList();
            return records;
        }

        public List<DeducationDealDetail> Select()
        {
            List<DeducationDealDetail> records = unitofwork.DeducationDealDetailRepository.Get().ToList();
            return records;
        }

        public DeducationDealDetail SelectByID(int ID)
        {
            DeducationDealDetail records = unitofwork.DeducationDealDetailRepository.Get(q => q.ID == ID).First();
            return records;
        }

        public Response Insert(DeducationDealDetail entity, int UserID, int DeducationDealID)
        {
            Response response = new Response();
            try
            {
                DeducationDeal dd = unitofwork.DeducationDealRepository.GetByID(DeducationDealID);

                long sum = unitofwork.DeducationDealDetailRepository.Get(q => q.DeducationDealID == dd.ID).Sum(q => q.Amount);
                sum = sum + entity.Amount;

                if (dd.TotalPrice < sum)
                {
                    entity.DeducationDealID = DeducationDealID;
                    unitofwork.DeducationDealDetailRepository.Insert(entity);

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
                    response = new Response { Code = -5, Message = "مجموع مبالغ اقساط از مبلغ کل بیشتر است", MessageType = MessageType.Error };
                }




            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(DeducationDealDetail entity, int UserID)
        {
            Response response = new Response();
            try
            {
                DeducationDeal dd = unitofwork.DeducationDealRepository.GetByID(entity.DeducationDealID);
                long sum = unitofwork.DeducationDealDetailRepository.Get(q => q.DeducationDealID == dd.ID).Sum(q => q.Amount);
                sum = sum + entity.Amount;

                if (dd.TotalPrice < sum)
                {

                    unitofwork.DeducationDealDetailRepository.Update(entity);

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
                    response = new Response { Code = -5, Message = "مجموع مبالغ اقساط از مبلغ کل بیشتر است", MessageType = MessageType.Error };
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
                unitofwork.DeducationDealDetailRepository.Delete(ID);
                var entity = unitofwork.DeducationDealDetailRepository.GetByID(ID);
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
