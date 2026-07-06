using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalGTTTiepNhanViewModel
    {
        public int Id { set; get; }
        public string Name { set; get; }
        public string Content { set; get; }
        public string FilePath { set; get; }
        public int? TrangThai { set; get; }
        public string ThoiDiemBaoGia { set; get; }
        public string ThoiHanBaoGia { set; get; }
        public virtual ICollection<PortalGTTNhomViewModel> PortalGTTNhoms { get; set; }
        public string DiaDiemBaoGia { get; set; }
        public string ToChucBaoGia { set; get; }
        public string Avatar { get; set; }
    }
}