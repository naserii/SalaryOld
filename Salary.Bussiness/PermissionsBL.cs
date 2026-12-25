using Salary.Model;
using Salary.Repository;
using Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Bussiness
{
    public class PermissionsBL
    {
        private UnitOfWork unitOfWork = new UnitOfWork();
        public List<Permissions> Select(int UserID)
        {
            List<Permissions> records = unitOfWork.PermissionsRepository.Get(q => q.UserID == UserID).ToList();
            return records;
        }

        public Permissions Select(int UserID, int ObjectID)
        {
            try
            {
                Permissions records = unitOfWork.PermissionsRepository.Get(q => q.UserID == UserID && q.ObjectID == ObjectID).ToList()[0];
                return records;
            }
            catch (Exception)
            {
                return null;
            }

        }


        public Response Insert(string IDs, int User_ID, string UserID)
        {
            Response response = new Response();
            try
            {
                List<Permissions> records = unitOfWork.PermissionsRepository.Get(q => q.UserID == User_ID).ToList();
                foreach (Permissions item in records)
                {
                    unitOfWork.PermissionsRepository.Delete(item.ID);
                }

                List<Permissions> entity = new List<Permissions>();

                if (IDs != null)
                {
                    List<int> objects = IDs.Split(',').Select(Int32.Parse).ToList();

                    for (int i = 0; i < objects.Count; i++)
                    {
                        entity.Add(new Permissions() { ObjectID = objects[i], UserID = User_ID });
                    }

                    unitOfWork.PermissionsRepository.Insert(entity);
                }

                int res = unitOfWork.Save(UserID);
                if (res >= 1)
                {
                    DBLogger.InsertLog2(Convert.ToInt32(UserID), entity.ToArray(), DBLogger.LogMode.Added);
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
