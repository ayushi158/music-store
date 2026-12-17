using ApplicationCore.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace MusicStoreNew.Common
{
    public static class Utility
    {

        public static Guid AdminId {
            get
            {
                string AdminId = ConfigurationManager.AppSettings["AdminId"];
                if(!string.IsNullOrEmpty(AdminId)&& Guid.TryParse(AdminId, out Guid parsedGuid))
                {
                    return parsedGuid;
                }
                return Guid.Empty;
            }
          }
        public static int PageSize { get; } = 10;

        public static MvcHtmlString NumericPager(this HtmlHelper helper, string urlFormat, int totalRecords, int currentPage, int pagerLength)
        {
            int pageSize = PageSize;
            int totalPages = (int)Math.Ceiling((double)totalRecords/ pageSize);

            //safety check
            if (currentPage > totalPages) currentPage = totalPages;
            if (currentPage < 1) currentPage = 1;

            int startPoint = ((currentPage - 1) / pagerLength) * pagerLength + 1;

            StringBuilder sb = new StringBuilder();
            // Total records
            sb.AppendFormat("<span class=\"me-3 align-self-center text-body-secondary\"><b>Total Records:</b> {0}</span>", totalRecords);

            sb.Append("<nav aria-label=\"Pagination\"><ul class=\"pagination mb-0\">");

            // First page and Previous page (disabled on page 1)
            bool onFirst = currentPage <= 1;
            AppendItem(sb, "&laquo;", "First page", onFirst ? null : string.Format(urlFormat, 1));
            AppendItem(sb, "&lsaquo;", "Previous page", onFirst ? null : string.Format(urlFormat, currentPage - 1));

            // Page numbers: the current page is shown as active and isn't clickable
            for (int i = 0; i < pagerLength && startPoint <= totalPages; i++, startPoint++)
            {
                if (currentPage == startPoint)
                {
                    sb.AppendFormat("<li class=\"page-item active\" aria-current=\"page\"><span class=\"page-link\">{0}</span></li>", startPoint);
                }
                else
                {
                    sb.AppendFormat("<li class=\"page-item\"><a class=\"page-link\" href=\"{0}\">{1}</a></li>", string.Format(urlFormat, startPoint), startPoint);
                }
            }

            // Next page and Last page (disabled on the last page)
            bool onLast = currentPage >= totalPages;
            AppendItem(sb, "&rsaquo;", "Next page", onLast ? null : string.Format(urlFormat, currentPage + 1));
            AppendItem(sb, "&raquo;", "Last page", onLast ? null : string.Format(urlFormat, totalPages));

            sb.Append("</ul></nav>");

            return new MvcHtmlString(sb.ToString());

        }

        // url == null means the button is disabled
        private static void AppendItem(StringBuilder sb, string symbol, string ariaLabel, string url)
        {
            if (url == null)
            {
                sb.AppendFormat("<li class=\"page-item disabled\"><span class=\"page-link\" aria-label=\"{0}\">{1}</span></li>", ariaLabel, symbol);
            }
            else
            {
                sb.AppendFormat("<li class=\"page-item\"><a class=\"page-link\" href=\"{0}\" aria-label=\"{1}\">{2}</a></li>", url, ariaLabel, symbol);
            }
        }

        public static Guid GetFormFieldGuidValue(HttpRequestBase request, string fieldName)
            {
            string value = string.Empty;
            Guid guidValue = Guid.Empty;
            if (request.Form[fieldName] != null)
                value = request.Form[fieldName];
            if(!string.IsNullOrEmpty(value))
            {
                Guid.TryParse(value, out guidValue);
            }
            return guidValue;
        }
        public static int GetFormFieldIntValue(HttpRequestBase request, string fieldName)
        {
            string value = string.Empty;
            int returnValue = Helper.IntErrorValue;
            if (request.Form[fieldName] != null)
                value = request.Form[fieldName];
            if (!int.TryParse(value, out returnValue))
            {
                returnValue = Helper.IntErrorValue;
            }
            return returnValue;
        }
        public static decimal GetFormFieldDecimalValue(HttpRequestBase request, string fieldName)
        {
            string value = string.Empty;
            decimal returnValue = Helper.DecimalErrorValue;
            if (request.Form[fieldName] != null)
                value = request.Form[fieldName];
            if (!decimal.TryParse(value, out returnValue))
            {
                returnValue = Helper.DecimalErrorValue;
            }
            return returnValue;
        }

        public static string GetFormFieldStringValue(HttpRequestBase request, string fieldName)
        {
                string value = string.Empty;

                if (request.Form[fieldName] != null)
                    value = request.Form[fieldName];

                if (!string.IsNullOrEmpty(value))
                    return value.Trim();

            return string.Empty;
         }

        public static string GetDisplayTextForInt(int value)
        {
            if(value == Helper.IntErrorValue)
            {
                return string.Empty;
            }
            return value.ToString();
        }

        public static string GetDisplayTextForDecimal(decimal value)
        {
            if(value == Helper.DecimalErrorValue)
            {
                return string.Empty;
            }
            return value.ToString();
        }

        }
}