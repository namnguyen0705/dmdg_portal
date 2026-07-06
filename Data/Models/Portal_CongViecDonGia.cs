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
    public class Portal_CongViecDonGia:CongViecBaseModel
    {
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Công tác")]
        public string CongTac { get; set; }
        [Display(Name = "Đơn vị")]
        public string DonVi { get; set; }
        [Display(Name = "Vật liệu (đồng)")]
        public double? VatLieu { get; set; }
        [Display(Name = "Nhân công (đồng)")]
        public double? NhanCong { get; set; }
        [Display(Name = "Máy (đồng)")]
        public double? May { get; set; }
        [Display(Name = "Đơn giá (đồng)")]
        public double? DonGia { get; set; }
    }
}
