using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebAPI.Infrastructure.Extensions
{
    public static class MenuActive
    {
        public static string NgonNgu(this HtmlHelper html, string url)
        {
            var array = url.Split('/');
            if(array.Count() > 2)
            {
                if(array[1] == "vi")
                {
                    return "vi";
                }
                if(array[1] == "en")
                {
                    return "en";
                }
            }
            return "vi";
        }
    }
}