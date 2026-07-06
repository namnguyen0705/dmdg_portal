using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Abstract;

namespace Data.Models
{
    public class Portal_CongViecDinhMuc_ChiPhiGianTiep:Portal_CongViecDinhMucBase
    {
        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual Portal_CongViecDinhMuc_ChiPhiGianTiep Parent { get; set; }
        [MaxLength(500)]
        [Display(Name = "Loại công trình")]
        public string LoaiCongTrinh { get; set; }
        [Display(Name = "Chi phí xây dựng và thiết bị (chưa có thuế GTGT) (tỷ đồng)")]
        public double? ChiPhiXayDungVaThietBi { get; set; }
        [Display(Name = "Chi phí xây dựng (chưa có thuế GTGT) (tỷ đồng)")]
        public double? ChiPhiXayDung { get; set; }
        [Display(Name = "Chi phí thiết bị (chưa có thuế GTGT) (tỷ đồng)")]
        public double? ChiPhiThietBi { get; set; }
        [Display(Name = "Định mức chi phí (%)")]
        public double? DinhMucChiPhi { get; set; }
        [Display(Name = "Hệ số điều chỉnh")]
        public double? HeSoDieuChinh { get; set; }
    }
}
