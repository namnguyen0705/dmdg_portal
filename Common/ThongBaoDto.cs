using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class ThongBaoDto
    {
        public int Id { set; get; }

        public string Title { set; get; }

        public string Content { set; get; }

        public string Link { set; get; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { set; get; }

        public int Status { set; get; }
        public string TenUser { set; get; }
        public bool HasRead { set; get; }
    }
}
