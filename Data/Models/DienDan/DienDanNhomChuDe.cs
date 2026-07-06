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
    public class DienDanNhomChuDe: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public string Ten { set; get; }
        public string MoTa { set; get; }
        public int? SoThuTu { set; get; }
        public virtual ICollection<DienDanChuDe> ChuDes { set; get; }
        public int NhomQuanTri { set; get; }
    }
}
