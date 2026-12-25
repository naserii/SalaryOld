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
    public class PersonnelInsuranceOptionBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<PersonnelInsuranceOption> Select(int PersonnelOptionlID)
        {
            List<PersonnelInsuranceOption> records = unitofwork.PersonnelInsuranceOptionRepository.Get().Where(q => q.PersonnelOptionlID == PersonnelOptionlID).ToList();
            return records;
        }

        public PersonnelInsuranceOption SelectLast(int PersonnelOptionlID)
        {
            PersonnelInsuranceOption records = unitofwork.PersonnelInsuranceOptionRepository.Get(q => q.PersonnelOptionlID == PersonnelOptionlID).OrderByDescending(q => q.EffectiveDate).First();
            return records;
        }

        public List<PersonnelInsuranceOption> Select()
        {
            List<PersonnelInsuranceOption> records = unitofwork.PersonnelInsuranceOptionRepository.Get().ToList();
            return records;
        }

        public Response Insert(PersonnelInsuranceOption entity, int UserID, int PersonnelOptionlID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.PersonnelInsuranceOptionRepository.Get().Any(q => q.PersonnelOptionlID == entity.PersonnelOptionlID && q.EffectiveDate.Date == entity.EffectiveDate.Date))
                {
                    entity.PersonnelOptionlID = PersonnelOptionlID;
                    unitofwork.PersonnelInsuranceOptionRepository.Insert(entity);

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
                    response = new Response { Code = -5, Message = "تاریخ موثر یکتا میباشد", MessageType = MessageType.Error };

                }


            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(PersonnelInsuranceOption entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.PersonnelInsuranceOptionRepository.Get().Any(q => q.ID != entity.ID && q.PersonnelOptionlID == entity.PersonnelOptionlID && q.EffectiveDate.Date == entity.EffectiveDate.Date))
                {

                    unitofwork.PersonnelInsuranceOptionRepository.Update(entity);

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
                    response = new Response { Code = -5, Message = "تاریخ موثر یکتا میباشد", MessageType = MessageType.Error };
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
                unitofwork.PersonnelInsuranceOptionRepository.Delete(ID);
                var entity = unitofwork.PersonnelInsuranceOptionRepository.GetByID(ID);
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
