using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class Portal_DXSVDTLoaiCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int IDDeXuat { get; set; }
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Loại công trình")]
        public string LoaiCongTrinh { get; set; }
        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; }
        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }
        [Display(Name = "IdParent")]
        public string IdParent { get; set; }

        [ForeignKey("IDDeXuat")]
        public virtual Portal_DXSuatVonDauTu Portal_DXSuatVonDauTu { set; get; }
    }
}
