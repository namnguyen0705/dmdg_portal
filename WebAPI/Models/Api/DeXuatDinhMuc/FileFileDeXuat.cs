using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Api.DeXuatDinhMuc
{
    public class FileFileDeXuat
    {
        public int IdDinhMuc { get; set; }
        public Portal_FileDeXuat Portal_FileDeXuat { get; set; }
    }

    public class FileDeXuat
    {
        public int IdDeXuat { get; set; }
        public Portal_FileDeXuat Portal_FileDeXuat { get; set; }
    }
}