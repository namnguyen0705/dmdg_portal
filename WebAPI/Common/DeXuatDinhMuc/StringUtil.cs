using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Common.DeXuatDinhMuc
{
    public static class StringUtil
    {
        public static bool IsExcelFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return false;
            if (filePath.EndsWith(".xlsx")) return true;
            return false;
        }
    }
}