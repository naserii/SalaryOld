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
    public class DeducationDealBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<DeducationDeal> Select()
        {
            List<DeducationDeal> records = unitofwork.DeducationDealRepository.Get().ToList();
            return records;
        }

        public List<DeducationDeal> SelectByPersonnelID(int PersonnelID)
        {
            List<DeducationDeal> records = unitofwork.DeducationDealRepository.Get(q => q.PersonnelID == PersonnelID).ToList();
            return records;
        }

        public DeducationDeal Select(int ID)
        {
            DeducationDeal records = unitofwork.DeducationDealRepository.GetByID(ID);
            return records;
        }
        public Response Insert(DeducationDeal entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.DeducationDealRepository.Get().Any(q => q.PersonnelID == entity.PersonnelID && q.DeducationDealTypelID == entity.DeducationDealTypelID))
                {
                    entity.CreateDate = DateTime.Now;
                    entity.CreateUserID = UserID;
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.DeducationDealRepository.Insert(entity);

                    int res = unitofwork.Save(UserID.ToString());

                    if (res >= 1)
                    {
                        DBLogger.InsertLog(UserID, entity, DBLogger.LogMode.Added);
                        if (res == 1)
                        {
                            long total = 0;
                            int y, m, d;
                            Hico.Common.DateConvert.GregorianToJalali(DateTime.Now, out y, out m, out d);
                            string date = y.ToString("0000") + "/" + m.ToString("00") + "/" + d.ToString("00");
                            int MonthCounter = m;

                            for (int i = 1; i <= entity.NumberOfInstallments; i++)
                            {
                                DeducationDealDetail ddd = new DeducationDealDetail();
                                ddd.Amount = entity.TotalPrice / entity.NumberOfInstallments;
                                ddd.DeducationDealID = entity.ID;
                                ddd.InstallmentNumber = i;

                                MonthCounter++;

                                if (MonthCounter > 12)
                                {
                                    y++;
                                    MonthCounter = 1;
                                }

                                date = y.ToString("0000") + "/" + (MonthCounter).ToString("00") + "/" + d.ToString("00");
                                ddd.Date = Hico.Common.DateConvert.JalaliToGregorian(date);
                                total = total + ddd.Amount;

                                if (total == entity.TotalPrice || total < entity.TotalPrice)
                                {
                                    unitofwork.DeducationDealDetailRepository.Insert(ddd);
                                    res = unitofwork.Save(UserID.ToString());
                                }

                                if (total > entity.TotalPrice)
                                {
                                    total = total - ddd.Amount;
                                    ddd.Amount = entity.TotalPrice - total;
                                    unitofwork.DeducationDealDetailRepository.Insert(ddd);
                                    res = unitofwork.Save(UserID.ToString());
                                    break;
                                }

                            }


                        }
                        response = response.GetResponse(MessageType.Success);
                    }
                    else
                        response = response.GetResponse(res);
                }
                else
                {
                    response = new Response { Code = -5, Message = "برای این کاربر نوع کسورات توافقی دیگری تعریف شده است", MessageType = MessageType.Error };
                }


            }
            catch (Exception ex)
            {
                response = response.GetResponse(MessageType.Error);
            }
            
            return response;
        }


        public Response Update(DeducationDeal entity, int UserID)
        {
            Response response = new Response();
            try
            {
                if (!unitofwork.DeducationDealRepository.Get().Any(q => q.ID != entity.ID && q.PersonnelID == entity.PersonnelID && q.DeducationDealTypelID == entity.DeducationDealTypelID))
                {
                    entity.LastUpdateDate = DateTime.Now;
                    entity.LastUpdateUserID = UserID;
                    unitofwork.DeducationDealRepository.Update(entity);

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
                    response = new Response { Code = -5, Message = "برای این کاربر نوع کسورات توافقی دیگری تعریف شده است", MessageType = MessageType.Error };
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
                unitofwork.DeducationDealRepository.Delete(ID);
                var entity = unitofwork.DeducationDealRepository.GetByID(ID);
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
