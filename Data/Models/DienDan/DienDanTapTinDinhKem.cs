using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.DienDan
{
    public class DienDanTapTinDinhKem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int? IdBaiViet { set; get; }
        public int? IdBinhLuan { set; get; }
        public string TenTapTin { set; get; }
        public double Size { set; get; }
        public string DuongDan { set; get; }
        public int View { set; get; }
        [ForeignKey("IdBaiViet")]
        public virtual DienDanBaiViet BaiViet { set; get; }
        [ForeignKey("IdBinhLuan")]
        public virtual DienDanBinhLuan BinhLuan { set; get; }
    }
}
