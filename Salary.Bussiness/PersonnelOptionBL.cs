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
    public class PersonnelOptionBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<PersonnelOption> Select()
        {
                List<PersonnelOption> records = unitofwork.PersonnelOptionRepository.Get().ToList();
                return records;
        }

        public PersonnelOption SelectByPersonnelID(int PersonnelID)
        {
            PersonnelOption records = unitofwork.PersonnelOptionRepository.Get(q => q.PersonnelID == PersonnelID).First();
            return records;
        }

        public PersonnelOption Select(int ID)
        {
            PersonnelOption records = unitofwork.PersonnelOptionRepository.GetByID(ID);
            return records;
        }

        public Response Insert(PersonnelOption entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.PersonnelOptionRepository.Get().Any(q => q.PersonnelID == entity.PersonnelID))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.PersonnelOptionRepository.Insert(entity);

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
                    response = new Response() { Code = -5 , Message = "برای این پرسنل قبلا تنظیمات ثبت شده است" , MessageType = MessageType.Error };
                }


            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(PersonnelOption entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.PersonnelOptionRepository.Get().Any(q => q.ID != entity.ID && q.PersonnelID == entity.PersonnelID))
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.PersonnelOptionRepository.Update(entity);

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
                    response = new Response() { Code = -5 , Message = "برای این پرسنل قبلا تنظیمات ثبت شده است" , MessageType = MessageType.Error };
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
                unitofwork.PersonnelOptionRepository.Delete(ID);
                var entity = unitofwork.PersonnelOptionRepository.GetByID(ID);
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
