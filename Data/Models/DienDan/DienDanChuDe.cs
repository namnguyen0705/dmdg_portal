using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Abstract;

namespace Data.Models.DienDan
{
    public class DienDanChuDe: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int IdNhomChuDe { set; get; }
        public string Ten { set; get; }
        public string Alias { set; get; }
        public string Icon { set; get; }
        public int? SoThuTu { set; get; }
        public int SoChuDe { set; get; }
        public int SoBaiViet { set; get; }
        public string MoTa { set; get; }
        
        [ForeignKey("IdNhomChuDe")]
        public virtual DienDanNhomChuDe NhomChuDe { set; get; }
        public virtual ICollection<DienDanBaiViet> BaiViets { set; get; }
    }
}
