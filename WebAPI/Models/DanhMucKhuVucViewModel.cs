using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public class DanhMucKhuVucViewModel
    {
        public int ID { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public int TotalRow { set; get; }
    }
}
