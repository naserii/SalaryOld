using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    public class DBLogger
    {
        public static List<DBLogs> GetLogs(Context Context, int UserID)
        {
            List<DBLogs> Logs = new List<DBLogs>();

            var changeTrack = Context.ChangeTracker.Entries().Where(p => p.State == EntityState.Added || p.State == EntityState.Modified || p.State == EntityState.Deleted);

            foreach (var entry in changeTrack)
            {
                if (entry.Entity != null)
                {
                    string action = string.Empty;

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            action = "جدید";
                            break;
                        case EntityState.Modified:
                            action = "ویرایش";
                            break;
                        case EntityState.Deleted:
                            action = "حذف";
                            break;
                        default:
                            action = "جدید";
                            break;
                    }

                    string xmldata = "<row>";
                    string htmldata = "<table>";

                    foreach (string prop in entry.CurrentValues.PropertyNames)
                    {
                        xmldata += "<" + prop + ">" + Convert.ToString(entry.CurrentValues[prop]) + "</" + prop + ">";
                    }

                    xmldata += "</row>";


                    foreach (string prop in entry.CurrentValues.PropertyNames)
                    {
                        MemberInfo property = entry.Entity.GetType().GetProperty(prop);
                        if (property.GetCustomAttributes(typeof(DisplayNameAttribute), true).Count() > 0)
                        {
                            var DisplayName = property.GetCustomAttributes(typeof(DisplayNameAttribute), true).Cast<DisplayNameAttribute>().Single().DisplayName;
                            htmldata += "<tr><td>" + DisplayName + " : </td><td>" + Convert.ToString(entry.CurrentValues[prop]) + "</td></tr>";
                        }
                    }
                    htmldata += "</table>";


                    DBLogs log = new DBLogs();
                    log.Action = action;
                    log.Date = DateTime.Now;
                    log.RecordID = Convert.ToInt32(entry.CurrentValues["ID"]);
                    log.TableNameEN = ObjectContext.GetObjectType(entry.Entity.GetType()).Name;
                    log.TableNameFA = ObjectContext.GetObjectType(entry.Entity.GetType()).GetCustomAttributes(typeof(DisplayNameAttribute), true).Cast<DisplayNameAttribute>().Single().DisplayName;
                    log.UserID = UserID;
                    log.XMLData = xmldata;
                    log.HtmlData = htmldata;

                    long? parentid = null;
                    if (entry.State != EntityState.Added)
                    {
                        if (Context.DBLogs.Any(q => q.TableNameEN == log.TableNameEN && q.RecordID == log.RecordID))
                        {
                            parentid = Context.DBLogs.Where(q => q.TableNameEN == log.TableNameEN && q.RecordID == log.RecordID).OrderBy(q => q.ID).First().ID;
                        }
                    }
                    log.Parent_ID = parentid;


                    Logs.Add(log);

                }
            }
            return Logs;
        }

        public enum LogMode { Added = 1, Modified = 2, Deleted = 3 }

        public static void InsertLog(int UserID, object Entity, LogMode Mode)
        {
            Type EntityType = Entity.GetType();

            string action = string.Empty;

            switch (Mode)
            {
                case LogMode.Added:
                    action = "جدید";
                    break;
                case LogMode.Modified:
                    action = "ویرایش";
                    break;
                case LogMode.Deleted:
                    action = "حذف";
                    break;
                default:
                    action = "جدید";
                    break;
            }

            string xmldata = "<row>";
            string htmldata = "<table>";
            IList<PropertyInfo> props = new List<PropertyInfo>(EntityType.GetProperties());
            foreach (PropertyInfo prop in props)
            {
                xmldata += "<" + prop.Name + ">" + Convert.ToString(prop.GetValue(Entity)) + "</" + prop.Name + ">";
            }

            xmldata += "</row>";


            foreach (PropertyInfo prop in props)
            {
                MemberInfo property = EntityType.GetProperty(prop.Name);
                if (property.GetCustomAttributes(typeof(DisplayNameAttribute), true).Count() > 0)
                {
                    var DisplayName = property.GetCustomAttributes(typeof(DisplayNameAttribute), true).Cast<DisplayNameAttribute>().Single().DisplayName;
                    htmldata += "<tr><td>" + DisplayName + " : </td><td>" + Convert.ToString(prop.GetValue(Entity)) + "</td></tr>";
                }
            }
            htmldata += "</table>";

            DBLogs log = new DBLogs();
            log.Action = action;
            log.Date = DateTime.Now;
            log.RecordID = Convert.ToInt32(EntityType.GetProperties().First(q => q.Name == "ID").GetValue(Entity));
            log.TableNameEN = ObjectContext.GetObjectType(EntityType).Name;
            log.TableNameFA = ObjectContext.GetObjectType(EntityType).GetCustomAttributes(typeof(DisplayNameAttribute), true).Cast<DisplayNameAttribute>().Single().DisplayName;
            log.UserID = UserID;
            log.XMLData = xmldata;
            log.HtmlData = htmldata;

            Context ctx = new Context();

            long? parentid = null;

            if (ctx.DBLogs.Any(q => q.TableNameEN == log.TableNameEN && q.RecordID == log.RecordID))
            {
                parentid = ctx.DBLogs.Where(q => q.TableNameEN == log.TableNameEN && q.RecordID == log.RecordID).OrderByDescending(q => q.ID).First().ID;
            }

            log.Parent_ID = parentid;


            ctx.DBLogs.Add(log);
            ctx.SaveChanges();



        }

        public static void InsertLog2(int UserID, object[] Entities, LogMode Mode)
        {
            Context ctx = new Context();
            foreach (object Entity in Entities)
            {
                Type EntityType = Entity.GetType();

                string action = string.Empty;

                switch (Mode)
                {
                    case LogMode.Added:
                        action = "جدید";
                        break;
                    case LogMode.Modified:
                        action = "ویرایش";
                        break;
                    case LogMode.Deleted:
                        action = "حذف";
                        break;
                    default:
                        action = "جدید";
                        break;
                }

                string xmldata = "<row>";
                string htmldata = "<table>";
                IList<PropertyInfo> props = new List<PropertyInfo>(EntityType.GetProperties());
                foreach (PropertyInfo prop in props)
                {
                    xmldata += "<" + prop.Name + ">" + Convert.ToString(prop.GetValue(Entity)) + "</" + prop.Name + ">";
                }

                xmldata += "</row>";


                foreach (PropertyInfo prop in props)
                {
                    MemberInfo property = EntityType.GetProperty(prop.Name);
                    var DisplayName = property.GetCustomAttributes(typeof(DisplayNameAttribute), true).Cast<DisplayNameAttribute>().Single().DisplayName;
                    htmldata += "<tr><td>" + DisplayName + " : </td><td>" + Convert.ToString(prop.GetValue(Entity)) + "</td></tr>";
                }
                htmldata += "</table>";

                DBLogs log = new DBLogs();
                log.Action = action;
                log.Date = DateTime.Now;
                log.RecordID = Convert.ToInt32(EntityType.GetProperties().First(q => q.Name == "ID").GetValue(Entity));
                log.TableNameEN = ObjectContext.GetObjectType(EntityType).Name;
                log.TableNameFA = ObjectContext.GetObjectType(EntityType).GetCustomAttributes(typeof(DisplayNameAttribute), true).Cast<DisplayNameAttribute>().Single().DisplayName;
                log.UserID = UserID;
                log.XMLData = xmldata;
                log.HtmlData = htmldata;


                long? parentid = null;

                if (ctx.DBLogs.Any(q => q.TableNameEN == log.TableNameEN && q.RecordID == log.RecordID))
                {
                    parentid = ctx.DBLogs.Where(q => q.TableNameEN == log.TableNameEN && q.RecordID == log.RecordID).OrderByDescending(q => q.ID).First().ID;
                }

                log.Parent_ID = parentid;


                ctx.DBLogs.Add(log);

            }


            ctx.SaveChanges();



        }


    }
}
