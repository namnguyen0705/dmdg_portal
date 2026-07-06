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
    public class Portal_CongViecSuatVonDauTu:CongViecBaseModel
    {
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Loại công trình")]
        public string LoaiCongTrinh { get; set; }
        [Display(Name = "Nhóm công trình")]
        public string NhomCongTrinh { get; set; }
        [Display(Name = "Công trình")]
        public string CongTrinh { get; set; }
        [Display(Name = "Đơn vị")]
        public string DonVi { get; set; }
        [Display(Name = "Suất vốn đầu tư")]
        public string SuatVonDauTu { get; set; }
        [Display(Name = "Chi phí xây dựng")]
        public double? ChiPhiXayDung { get; set; }
        [Display(Name = "Chi phí thiết bị")]
        public double? ChiPhiThietBi { get; set; }
    }
}
