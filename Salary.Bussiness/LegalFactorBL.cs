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
    public class LegalFactorBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<LegalFactor> Select()
        {
            List<LegalFactor> records = unitofwork.LegalFactorRepository.Get().ToList();
            return records;
        }

        public List<LegalFactor> Select(int TypeID)
        {
            List<LegalFactor> records = unitofwork.LegalFactorRepository.Get(q => q.NatureID == TypeID).ToList();
            return records;
        }

        public LegalFactor SelectByID(int ID)
        {
            LegalFactor records = unitofwork.LegalFactorRepository.Get(q => q.ID == ID).First();
            return records;
        }

        public Response Insert(LegalFactor entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.LegalFactorRepository.Get().Any(q => q.Title == entity.Title))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.LegalFactorRepository.Insert(entity);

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

        public Response Update(LegalFactor entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.LegalFactorRepository.Get().Any(q => q.ID != entity.ID && q.Title == entity.Title))
                {


                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.LegalFactorRepository.Update(entity);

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
                unitofwork.LegalFactorRepository.Delete(ID);
                var entity = unitofwork.LegalFactorRepository.GetByID(ID);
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
