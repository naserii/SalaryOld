using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.MVCUI
{
    public enum LogType
    {
        Info = 0,
        Error = 1,
        Fatal = 2,
        Warn = 3,
        Debug = 4
    }

    public class Logger
    {
        public Logger()
        {

        }

        public static void SaveLog(string text, LogType logType)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            switch (logType)
            {
                case LogType.Error:
                    LogManager.GetLogger("ErrorLogger").Error(text);
                    break;

                case LogType.Info:
                    LogManager.GetLogger("InfoLogger").Info(text);
                    break;

                case LogType.Fatal:
                    LogManager.GetLogger("FatalLogger").Fatal(text);
                    break;

                case LogType.Warn:
                    LogManager.GetLogger("WarnLogger").Warn(text);
                    break;

                case LogType.Debug:
                    LogManager.GetLogger("DebugLogger").Debug(text);
                    break;

                default:
                    LogManager.GetLogger("InfoLogger").Info(text);
                    break;
            }
        }

        public static void SaveLog(string text, LogType logType, Exception ex)
        {
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            switch (logType)
            {
                case LogType.Error:
                    LogManager.GetLogger("ErrorLogger").Error(text, ex);
                    break;

                case LogType.Info:
                    LogManager.GetLogger("InfoLogger").Info(text, ex);
                    break;

                case LogType.Fatal:
                    LogManager.GetLogger("FatalLogger").Fatal(text, ex);
                    break;

                case LogType.Warn:
                    LogManager.GetLogger("WarnLogger").Warn(text, ex);
                    break;

                case LogType.Debug:
                    LogManager.GetLogger("DebugLogger").Debug(text, ex);
                    break;

                default:
                    LogManager.GetLogger("InfoLogger").Info(text, ex);
                    break;
            }
        }

        public static void SaveLog(string text)
        {
            SaveLog(text, LogType.Error);
        }
    }
}
