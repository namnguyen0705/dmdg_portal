using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class ThongBaoViewModel
    {
        public int Id { set; get; }

        public string Title { set; get; }

        public string Content { set; get; }

        public string Link { set; get; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { set; get; }

        public int Status { set; get; }
        public virtual ICollection<ThongBaoUserViewModel> ThongBaoUsers { get; set; }
    }
}