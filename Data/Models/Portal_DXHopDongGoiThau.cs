using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_DXHopDongGoiThau
    {
        public int Id { get; set; }
        [Display(Name = "Tên gói thầu")]
        public string TenGoiThau { get; set; }
        [Display(Name = " Giá gói thầu(đồng)")]
        public double? GiaGoiThau { get; set; }
        [Display(Name = "Giá trúng thầu(đồng)")]
        public double? GiaTrungThau { get; set; }
        [Display(Name = "Hình thức lựa chọn nhà thầu")]
        public string HinhThucLuaChonNhaThau { get; set; }
        [Display(Name = "Lĩnh vực đấu thầu")]
        public string LinhVucDauThau { get; set; }
        [Display(Name = "Loại hợp đồng")]
        public string LoaiHopDong { get; set; }
        [Display(Name = "Giá hợp đồng (đồng)")]
        public double? GiaHopDong { get; set; }
        [Display(Name = "Tính chất hợp đồng")]
        public string TinhChatHopDong { get; set; }
        [Display(Name = "Số và ký hiệu hợp đồng")]
        public string SoHopDong { get; set; }
        [Display(Name = "Ngày ký hợp đồng")]
        public string NgayKyHopDong { get; set; }
        [Display(Name = "Thời gian thực hiện trong hợp đồng")]
        public string ThoiGianThucHienHopDong { get; set; }
        [Display(Name = "Giá trị quyết toán(đồng)")]
        public double? GiaTriQuyetToan { get; set; }
        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }
        public int IDDuAn { get; set; }
    }
}
