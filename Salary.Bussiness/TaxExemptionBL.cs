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
    public class TaxExemptionBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<TaxExemption> Select()
        {
            List<TaxExemption> records = unitofwork.TaxExemptionRepository.Get().ToList();
            return records;
        }
        public TaxExemption Select(int TaxExmptionID)
        {
            TaxExemption records = unitofwork.TaxExemptionRepository.GetByID(TaxExmptionID);
            return records;
        }
        public Response Insert(TaxExemption entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.TaxExemptionRepository.Get().Any(q => q.Title == entity.Title))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.TaxExemptionRepository.Insert(entity);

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
                    response = response.GetResponse(-5);
                }


            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(TaxExemption entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.TaxExemptionRepository.Get().Any(q => q.ID != entity.ID && q.Title == entity.Title))
                {

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.TaxExemptionRepository.Update(entity);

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
                    response = response.GetResponse(-5);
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
                unitofwork.TaxExemptionRepository.Delete(ID);
                var entity = unitofwork.TaxExemptionRepository.GetByID(ID);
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
