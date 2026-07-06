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
    public class Portal_CongViecNhanCong:CongViecBaseModel
    {
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Vùng")]
        public string Vung { get; set; }
        [Display(Name = "Khu vực")]
        public string KhuVuc { get; set; }
        [Display(Name = "Huyện")]
        public string Huyen { get; set; }
        [Display(Name = "Nhóm")]
        public string Nhom { get; set; }
        [Display(Name = "Loại công việc")]
        public string LoaiCongViec { get; set; }
        [Display(Name = "Cấp bậc")]
        public string CapBac { get; set; }
        [Display(Name = "Trình độ")]
        public string TrinhDo { get; set; }
        [Display(Name = "Điều kiện làm việc")]
        public string DieuKienLamViec { get; set; }
        [Display(Name = "Đơn vị")]
        public string DonVi { get; set; }
        [Display(Name = "Đơn giá")]
        public string DonGia { get; set; }
    }
}
