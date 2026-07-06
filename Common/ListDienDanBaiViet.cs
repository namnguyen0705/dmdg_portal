using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class ListDienDanBaiViet
    {
        public int Id { set; get; }
        public int IdChuDe { set; get; }
        public string Ten { set; get; }
        public string Alias { set; get; }
        public string MoTa { set; get; }
        public string NoiDung { set; get; }
        public int View { set; get; }
        public int SoBinhLuan { set; get; }
        public string TenTaiKhoanTao { set; get; }
        public string IdTaiKhoanTao { set; get; }
        public int SoLike { set; get; }
        public bool Ghim { set; get; }
        public bool FlagHome { set; get; }
    }
}
