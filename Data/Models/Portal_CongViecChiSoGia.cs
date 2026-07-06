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
    public class Portal_CongViecChiSoGia:CongViecBaseModel
    {
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Loại công trình")]
        public string LoaiCongTrinh { get; set; }
        [Display(Name = "Chỉ số giá so với năm gốc")]
        public double? ChiSoGiaSoVoiNamGoc { get; set; }
        [Display(Name = "Chỉ số giá so với cùng kỳ năm trước")]
        public double? ChiSoGiaSoVoiCungKyNamTruoc { get; set; }
        [Display(Name = "Chỉ số giá so với quý trước")]
        public double? ChiSoGiaSoVoiQuyTruoc { get; set; }
    }
}
