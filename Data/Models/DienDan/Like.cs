using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.DienDan
{
    public class Like
    {
        public int Id { set; get; }
        public int? IdBaiViet { set; get; }
        public int? IdBinhLuan { set; get; }
        public string IdUser { set; get; }
        [ForeignKey("IdBaiViet")]
        public virtual DienDanBaiViet BaiViet { set; get; }
        [ForeignKey("IdBinhLuan")]
        public virtual DienDanBinhLuan BinhLuan { set; get; }
        [ForeignKey("IdUser")]
        public virtual AppUser AppUser { set; get; }
    }
}
