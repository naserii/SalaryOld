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
    public class JobsTypeBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<JobsType> Select()
        {
            List<JobsType> records = unitofwork.JobsTypeRepository.Get().ToList();
            return records;
        }
        public Response Insert(JobsType entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.JobsTypeRepository.Get().Any(q => q.Title == entity.Title))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.JobsTypeRepository.Insert(entity);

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

        public Response Insert2(List<JobsType> entities, string UserID)
        {
            Response response = new Response();
            try
            {
                unitofwork.JobsTypeRepository.Insert(entities);

                int res = unitofwork.Save(UserID);
                if (res >= 1)
                {
                    DBLogger.InsertLog2(Convert.ToInt32(UserID), entities.ToArray(), DBLogger.LogMode.Added);
                    response = response.GetResponse(MessageType.Success);
                }
                else
                    response = response.GetResponse(res);
            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            //
            return response;
        }

        public Response Update(JobsType entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.JobsTypeRepository.Get().Any(q => q.ID != entity.ID && q.Title == entity.Title))
                {

                    var obj = unitofwork.JobsTypeRepository.Get(q => q.ID == entity.ID).First();

                    entity.CreateDate = obj.CreateDate;
                    entity.CreateUserID = obj.CreateUserID;

                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.JobsTypeRepository.Update(entity);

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
                unitofwork.JobsTypeRepository.Delete(ID);
                var entity = unitofwork.JobsTypeRepository.GetByID(ID);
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
