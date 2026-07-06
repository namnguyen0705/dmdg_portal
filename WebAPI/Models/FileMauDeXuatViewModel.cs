using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class FileMauDeXuatViewModel
    {
        public int Id { set; get; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string TapTin { get; set; }
        public string TenTapTin { get; set; }
        public int DungLuongTapTin { get; set; }

        public HttpPostedFile File { get; set; }
    }
}