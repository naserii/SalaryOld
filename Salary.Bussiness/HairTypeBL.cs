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
    public class HairTypeBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();

        public List<HairType> Select()
        {
                List<HairType> records = unitofwork.HairTypeRepository.Get().ToList();
                return records;
            
        }

        public Response Insert(HairType entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.HairTypeRepository.Get().Any(q => q.Title == entity.Title))
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    unitofwork.HairTypeRepository.Insert(entity);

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

        public Response Update(HairType entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.HairTypeRepository.Get().Any(q => q.ID != entity.ID && q.Title == entity.Title))
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.HairTypeRepository.Update(entity);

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
                unitofwork.HairTypeRepository.Delete(ID);
                var entity = unitofwork.HairTypeRepository.GetByID(ID);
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
