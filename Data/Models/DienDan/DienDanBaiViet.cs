using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Abstract;

namespace Data.Models.DienDan
{
    public class DienDanBaiViet: Auditable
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
        [MaxLength(128)]
        public string IdTaiKhoanTao { set; get; }
        public int SoLike { set; get; }
        public int PheDuyet { set; get; }
        public bool Ghim { set; get; }
        public bool FlagHome { set; get; }
        [ForeignKey("IdChuDe")]
        public virtual DienDanChuDe ChuDe { set; get; }
        [ForeignKey("IdTaiKhoanTao")]
        public virtual AppUser TaiKhoanTao { set; get; }
        public virtual ICollection<DienDanBinhLuan> BinhLuans { set; get; }
        public virtual ICollection<DienDanTapTinDinhKem> TapTinDinhKems { set; get; }
        public virtual ICollection<Like> Likes { set; get; }
        public bool? isViPham { get; set; }
    }
}
