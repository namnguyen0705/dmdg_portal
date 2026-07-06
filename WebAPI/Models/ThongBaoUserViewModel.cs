using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class ThongBaoUserViewModel
    {
        public int AnnouncementId { get; set; }
        public string UserId { get; set; }

        public bool HasRead { get; set; }
        public int ThongBaoId { get; set; }
    }
}