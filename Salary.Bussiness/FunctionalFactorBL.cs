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
    public class FunctionalFactorBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<FunctionalFactor> Select()
        {

            List<FunctionalFactor> records = unitofwork.FunctionalFactorRepository.Get().ToList();
            return records;

        }
        public FunctionalFactor Select(int FunctionalFactorID)
        {

            FunctionalFactor records = unitofwork.FunctionalFactorRepository.GetByID(FunctionalFactorID);
            return records;

        }
        public Response Insert(FunctionalFactor entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.FunctionalFactorRepository.Get().Any(q => q.Title == entity.Title))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.FunctionalFactorRepository.Insert(entity);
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
                    response = new Response { Code = -5, Message = "عنوان باید یکتا باشد", MessageType = MessageType.Error };
                }

            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }
        public Response Update(FunctionalFactor entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.FunctionalFactorRepository.Get().Any(q => q.ID != entity.ID && q.Title == entity.Title))
                {

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.FunctionalFactorRepository.Update(entity);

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
                    response = new Response { Code = -5, Message = "عنوان باید یکتا باشد", MessageType = MessageType.Error };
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
                unitofwork.FunctionalFactorRepository.Delete(ID);
                var entity = unitofwork.FunctionalFactorRepository.GetByID(ID);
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
