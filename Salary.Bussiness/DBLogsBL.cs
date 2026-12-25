using Salary.Model;
using Salary.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Bussiness
{
    public class DBLogsBL
    {
        private UnitOfWork unitOfWork = new UnitOfWork();

        public List<DBLogs> Select(int? UserID, string TableNameEN, DateTime? BeginDate, DateTime? EndDate, long? RecordID)
        {

            if (BeginDate == null)
            {
                BeginDate = unitOfWork.DBLogsRepository.Get().Min(q => q.Date);
            }

            if (EndDate == null)
            {
                EndDate = unitOfWork.DBLogsRepository.Get().Max(q => q.Date);
            }
            else
            {
                EndDate = Convert.ToDateTime(EndDate).AddDays(1);
            }

            List<DBLogs> records = new List<DBLogs>();

            if (RecordID == null)
            {
                if (UserID == null)
                {
                    records = unitOfWork.DBLogsRepository.Get(q => q.TableNameEN.Contains(TableNameEN) && q.Date >= BeginDate && q.Date <= EndDate).Take(1000).ToList();
                }
                else
                {
                    records = unitOfWork.DBLogsRepository.Get(q => q.UserID == UserID && q.TableNameEN.Contains(TableNameEN) && q.Date >= BeginDate && q.Date <= EndDate).Take(1000).ToList();
                }
            }
            else
            {
                records = unitOfWork.DBLogsRepository.Get(q => q.TableNameEN.Contains(TableNameEN) && q.RecordID == RecordID).Take(1000).ToList();
            }

            Base.ServiceLayer.UserWebAPIHelper UserHelper = new Base.ServiceLayer.UserWebAPIHelper();
            List<Base.ServiceLayer.ViewModels.UserViewModel> lst_User = UserHelper.Select2();

            records = records.Select(q => new DBLogs()
            {
                Action = q.Action,
                DateStr = Hico.Common.DateConvert.ShowDate(q.Date) + " " + q.Date.ToString("H:mm:ss"),
                ID = q.ID,
                Parent_ID = q.Parent_ID,
                RecordID = q.RecordID,
                TableNameFA = q.TableNameFA,
                UserID =  q.UserID ,
                UserName = lst_User.First(x => x.ID == q.UserID).UserName
            }).ToList();

            return records;
        }

        public DBLogs Select(long ID)
        {
            DBLogs record = unitOfWork.DBLogsRepository.GetByID(ID);
            return record;

        }

        public List<DBLogs> GetTables()
        {

            List<DBLogs> records = unitOfWork.DBLogsRepository.Get().Select(q => new DBLogs() { TableNameEN = q.TableNameEN, TableNameFA = q.TableNameFA }).Distinct(new DBLogsComparer()).ToList();


            return records;
        }

        public class DBLogsComparer : IEqualityComparer<DBLogs>
        {
            #region IEqualityComparer<DBLogs> Members

            public bool Equals(DBLogs x, DBLogs y)
            {
                return x.TableNameEN.Equals(y.TableNameEN);
            }

            public int GetHashCode(DBLogs obj)
            {
                return obj.TableNameEN.GetHashCode();
            }

            #endregion
        }

    }
}
