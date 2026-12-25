using Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Salary.MVCUI
{
    public class JsonData
    {
        public string Script { get; set; }
        public string Html { get; set; }
        public bool Success { get; set; }
    }


    public class MessageBox
    {
        public static JavaScriptResult Show(string message, MessageType type = MessageType.Alert, string CutomeJS = "", bool modal = true, MessageAlignment layout = MessageAlignment.Center, bool dismissQueue = true)
        {
            string txt = "$.noty.closeAll(); noty({ text: \"" + message + "\", type: \"" + type.ToString().ToLower() + "\", layout: \"" + layout.ToString().ToLower() + "\", dismissQueue: " + dismissQueue.ToString().ToLower() + ", modal: " + modal.ToString().ToLower() + " });";
            txt = txt + CutomeJS;
            return new JavaScriptResult() { Script = txt };
        }

        public static JavaScriptResult Show2(string message, MessageType type = MessageType.Alert, string CutomeJS = "", bool AddScriptTag = false, bool modal = true, MessageAlignment layout = MessageAlignment.Center, bool dismissQueue = true)
        {
            string txt = "$.noty.closeAll(); noty({ text: \"" + message + "\", type: \"" + type.ToString().ToLower() + "\", layout: \"" + layout.ToString().ToLower() + "\", dismissQueue: " + dismissQueue.ToString().ToLower() + ", modal: " + modal.ToString().ToLower() + " });";
            txt = txt + CutomeJS;
            if (AddScriptTag)
            {
                txt = "<script>" + txt + "</script>";
            }
            return new JavaScriptResult() { Script = txt };
        }
    }

    public enum MessageAlignment
    {
        Bottom,
        BottomCenter,
        BottomLeft,
        BottomRight,
        Center,
        CenterLeft,
        CenterRight,
        Inline,
        Top,
        TopCenter,
        TopLeft,
        TopRight
    }
}