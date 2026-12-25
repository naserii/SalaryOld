using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messages
{
    public enum MessageType
    {
        Success,
        Error,
        Information,
        Warning,
        Alert,
        Notification
    }

    public class Response
    {
        public int Code { get; set; }
        public MessageType MessageType { get; set; }
        public string Message { get; set; }



        public Response GetResponse(int Result)
        {
            List<Response> lst = GetList();

            if (lst.Any(q => q.Code == Result))
                return lst.First(q => q.Code == Result);
            else
                return lst.First(q => q.Code == -1);
        }

        public Response GetResponse(MessageType MessageType)
        {
            List<Response> lst = GetList();

            switch (MessageType)
            {
                case MessageType.Success:
                    return lst.First(q => q.Code == 0);
                case MessageType.Error:
                    return lst.First(q => q.Code == -1);
                case MessageType.Information:
                    return lst.First(q => q.Code == -1);
                case MessageType.Warning:
                    return lst.First(q => q.Code == -1);
                case MessageType.Alert:
                    return lst.First(q => q.Code == -1);
                case MessageType.Notification:
                    return lst.First(q => q.Code == -1);
                default:
                    return lst.First(q => q.Code == -1);
            }

        }

        private List<Response> GetList()
        {
            List<Response> lst = new List<Response>();
            lst.Add(new Response() { Code = 0, Message = "عملیات با موفقیت انجام شد", MessageType = MessageType.Success });

            lst.Add(new Response() { Code = -1, Message = "عملیات با شکست مواجه شد", MessageType = MessageType.Error });
            lst.Add(new Response() { Code = -2, Message = "به دلیل وابستگی رکورد به رکودر های دیگر عملیات انجام نشد", MessageType = MessageType.Error });
            lst.Add(new Response() { Code = -3, Message = "خطای هم زمانی پایگاه داده", MessageType = MessageType.Error });
            lst.Add(new Response() { Code = -4, Message = "خطای اعتبار سنجی پایگاه داده", MessageType = MessageType.Error });

            lst.Add(new Response() { Code = -5, Message = "موجودیتی با این عنوان قبلا تعریف شده است", MessageType = MessageType.Error });

            return lst;
        }

    }
}
