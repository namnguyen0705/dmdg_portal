using Data.Abstract.DeXuat;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_DXCongViecNhanCong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int IDDeXuat { get; set; }
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Vùng")]
        public string Vung { get; set; }
        [Display(Name = "Khu vực")]
        public string KhuVuc { get; set; }
        [Display(Name = "Quận/Huyện (*)")]
        public string Huyen { get; set; }
        [Display(Name = "Nhóm (*)")]
        public string Nhom { get; set; }
        [Display(Name = "Hệ số cấp bậc")]
        public string HeSoCapBac { get; set; }
        [Display(Name = "Cấp bậc (*)")]
        public string CapBac { get; set; }
        [Display(Name = "Trình độ")]
        public string TrinhDo { get; set; }
        [Display(Name = "Điều kiện làm việc")]
        public string DieuKienLamViec { get; set; }
        [Display(Name = "Đơn vị tính (*)")]
        public string DonVi { get; set; }
        [Display(Name = "Đơn giá (*)")]
        public string DonGia { get; set; }
        [Display(Name = "Tên nhân công (*)")]
        public string Ten { get; set; }

        [ForeignKey("IDDeXuat")]
        public virtual Portal_DXGiaNhanCong Portal_DXGiaNhanCong { set; get; }
    }
}
