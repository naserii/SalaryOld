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
    public class DeducationDealTypeBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<DeducationDealType> Select()
        {

            List<DeducationDealType> records = unitofwork.DeducationDealTypeRepository.Get().ToList();
            return records;

        }

        public DeducationDealType Select(int ID)
        {
            DeducationDealType records = unitofwork.DeducationDealTypeRepository.Get(q => q.ID == ID).First();
            return records;
        }

        public Response Insert(DeducationDealType entity, int UserID)
        {
            Response response = new Response();
            try
            {
                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.DeducationDealTypeRepository.Insert(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Added);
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


        public Response Update(DeducationDealType entity, int UserID)
        {

            Response response = new Response();
            try
            {
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.DeducationDealTypeRepository.Update(entity);

                int res = unitofwork.Save(UserID.ToString());
                if (res >= 1)
                {
                    DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Modified);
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

        public Response Delete(int ID, int UserID)
        {
            Response response = new Response();
            try
            {
                unitofwork.DeducationDealTypeRepository.Delete(ID);
                var entity = unitofwork.DeducationDealTypeRepository.GetByID(ID);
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
