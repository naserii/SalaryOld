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
    public class RecordFunctionBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<RecordFunction> Select(int PersonnelID, int Year, int Month)
        {
            List<RecordFunction> records = unitofwork.RecordFunctionRepository.Get(q => q.PersonnelID == PersonnelID && q.Month == Month && q.Year == Year).ToList();
            return records;
        }

        public List<RecordFunction> Select()
        {
            List<RecordFunction> records = unitofwork.RecordFunctionRepository.Get().ToList();
            return records;
        }

        public List<RecordFunction> Select(int PersonnelID, int Year, int Month , int FunctionalFactorID)
        {
            List<RecordFunction> records = unitofwork.RecordFunctionRepository.Get(q => q.FunctionalFactorID == FunctionalFactorID && q.PersonnelID == PersonnelID && q.Month == Month && q.Year == Year).ToList();
            return records;
        }

        public long Sum(int PersonnelID, int Year, int Month , int FunctionalFactorID)
        {
            long sum = 0;
            List<RecordFunction> records = unitofwork.RecordFunctionRepository.Get(q => q.FunctionalFactorID == FunctionalFactorID &&  q.PersonnelID == PersonnelID && q.Month == Month && q.Year == Year).ToList();
            FunctionalFactorBL ff_hepler = new FunctionalFactorBL();

            foreach (var item in records)
            {
                FunctionalFactor ff = ff_hepler.Select(item.ID);
                if(ff.TypeID == (int)StaticData.FunctionalFactorType.Time)
                {
                    sum += item.Hour;
                }
                else
                {
                    sum += item.Number;
                }
            }
            return sum;
        }

        public Response Insert(RecordFunction entity, int UserID)
        {
            Response response = new Response();
            try
            {
                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserID;
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.RecordFunctionRepository.Insert(entity);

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


        public Response Update(RecordFunction entity, int UserID)
        {
            Response response = new Response();
            try
            {

                var obj = unitofwork.RecordFunctionRepository.Get(q => q.ID == entity.ID).First();

                entity.CreateDate = obj.CreateDate;
                entity.CreateUserID = obj.CreateUserID;

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserID;
                unitofwork.RecordFunctionRepository.Update(entity);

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
                unitofwork.RecordFunctionRepository.Delete(ID);
                var entity = unitofwork.RecordFunctionRepository.GetByID(ID);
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
