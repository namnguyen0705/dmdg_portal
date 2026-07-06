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
    public class DienDanBinhLuan: Auditable
    {
        public int Id { set; get; }
        public int IdBaiViet { set; get; }
        public string NoiDung { set; get; }
        public string TenTaiKhoanTao { set; get; }
        public int SoLike { set; get; }
        [MaxLength(128)]
        public string IdTaiKhoanTao { set; get; }
        [ForeignKey("IdTaiKhoanTao")]
        public virtual AppUser TaiKhoanTao { set; get; }
        [ForeignKey("IdBaiViet")]
        public virtual DienDanBaiViet BaiViet { set; get; }
        public virtual ICollection<DienDanTapTinDinhKem> TapTinDinhKems { set; get; }
        public virtual ICollection<Like> Likes { set; get; }
        public bool? isViPham { get; set; }
    }
}
