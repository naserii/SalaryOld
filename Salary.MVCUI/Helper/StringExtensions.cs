using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Salary.MVCUI
{
    public static class StringExtensions
    {
        public static string ReplaceHtmlEntities(this string html)
        {
            return (html.Replace("<", "&lt;").Replace(">", "&gt;"));
        }
        public static string UnReplaceHtmlEntities(this string text)
        {
            return (text.Replace("&lt;", "<").Replace("&gt;", ">"));
        }
        public static string GetFormula(this string text)
        {
            text = text.UnReplaceHtmlEntities();
            text = text.Replace("<span class=\"code\">", string.Empty);
            text = text.Replace("</span>", string.Empty);
            text = text.Replace("<br>", string.Empty);
            text = text.Replace("</ul>", string.Empty);
            text = text.Replace("<li class=\"ifblock\">", string.Empty);
            text = text.Replace("<li class=\"elseifblock\">", string.Empty);
            text = text.Replace("<li class=\"elseblock\">", string.Empty);
            text = text.Replace("</li>", string.Empty);
            text = text.Replace("<ul class=\"ifstatement\">", string.Empty);
            text = text.Replace("<img src=\"/Content/images/addIF.png\" title=\"افزودن گروه شرط\" onclick=\"addIF(this);\">", string.Empty);
            text = text.Replace("<img src=\"/Content/images/addIFElse.png\" title=\"افزودن شرط اضافی\" onclick=\"addElseIF(this);\">", string.Empty);
            text = text.Replace("<img src=\"/Content/images/AddElse.png\" title=\"افزودن حالت آخر\" onclick=\"AddElse(this);\">", string.Empty);

            text = text.Replace("<img src=\"/Content/images/deleteIF.png\" title=\"حذف شرط\" onclick=\"deleteIF(this ,'ifblock');\">", string.Empty);
            text = text.Replace("<img src=\"/Content/images/deleteIF.png\" title=\"حذف شرط\" onclick=\"deleteIF(this ,'elseifblock');\">", string.Empty);
            text = text.Replace("<img src=\"/Content/images/deleteIF.png\" title=\"حذف شرط\" onclick=\"deleteIF(this ,'elseblock');\">", string.Empty);

            text = text.Replace("<input type=\"text\" class=\"textFormula valid\" spellcheck=\"false\" aria-invalid=\"false\" value=\"", string.Empty);
            text = text.Replace("<input type=\"text\" class=\"textFormula\" spellcheck=\"false\" value=\"", string.Empty);
            text = text.Replace("<input type=\"text\" class=\"textFormula valid\" spellcheck=\"false\" value=\"", string.Empty);

            text = text.Replace("\">", string.Empty);
            text = text.Replace("aria-invalid=\"false\"", string.Empty);
            text = text.Replace("spellcheck=\"false\"", string.Empty);
            text = text.Replace("\" aria-invalid=\"false", string.Empty);
            text = text.Replace("<input type=\"text\" class=\"textFormula valid\" value=\"", string.Empty);


            text = text.Replace("  ", string.Empty);
            text = text.Replace("   ", string.Empty);
            text = text.Replace("\t", string.Empty);
            text = text.Replace("\n", string.Empty);

            return text;
        }

    }
}