using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_CongViecDinhMuc_ChiPhiTKXD : Portal_CongViecDinhMucBase
    {
        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public Portal_CongViecDinhMuc_ChiPhiTKXD Parent { get; set; }
        [MaxLength(500)]
        [Display(Name = "Loại công trình")]
        public string LoaiCongTrinh { get; set; }
        [MaxLength(500)]
        [Display(Name = "Cấp công trình")]
        public string CapCongTrinh { get; set; }
        [Display(Name = "Chi phí xây dựng (chưa có thuế GTGT) (tỷ đồng)")]
        public double? ChiPhiXayDung { get; set; }
        [Display(Name = "Định mức chi phí (%) theo chi phí xây dựng")]
        public double? ChiPhiXayDung1 { get; set; }
        [Display(Name = "Định mức chi phí (%) theo chi phí xây dựng")]
        public double? DinhMucChiPhiTheoCPXD { get; set; } //Định mức chi phí (%) theo chi phí xây dựng
        [Display(Name = "Chi phí xây dựng (chưa có thuế GTGT) (tỷ đồng)")]
        public double? DinhMucChiPhiTheoCPTB { get; set; } //Định mức chi phí (%) theo chi phí thiết bị
        [Display(Name = "Giá trị tuyệt đối")]
        public double? GiaTriTuyetDoi { get; set; }
        [Display(Name = "Hệ số điều chỉnh Hệ số thứ 1")]
        public double? HeSoDieuChinh1 { get; set; }
        [Display(Name = "Hệ số điều chỉnh Hệ số thứ 2")]
        public double? HeSoDieuChinh2 { get; set; }
        [Display(Name = "Hệ số điều chỉnh Hệ số thứ n")]
        public double? HeSoDieuChinhThuN { get; set; }
    }
}
