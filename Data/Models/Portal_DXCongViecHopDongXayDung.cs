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
    public class Portal_DXCongViecHopDongXayDung
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int IDDeXuat { get; set; }
        [Display(Name = "Gói thầu")]
        public string GoiThau { get; set; }
        [Display(Name = "Dự án/công trình")]
        public string DuAn { get; set; }
        [Display(Name = "Địa điểm")]
        public string DiaDiem { get; set; }
        [Display(Name = "Tổng mức đầu tư")]
        public double? TongMucDauTu { get; set; }
        [Display(Name = "Giá gói thầu")]
        public double? GiaGoiThau { get; set; }
        [Display(Name = "Giá trúng thầu")]
        public double? GiaTrungThau { get; set; }
        [Display(Name = "Hình thức lựa chọn nhà thầu")]
        public string HinhThucLuaChonNhaThau { get; set; }
        [Display(Name = "Giá trị hợp đồng")]
        public double? GiaTriHopDong { get; set; }
        [Display(Name = "Ngày ký hợp đồng")]
        public string NgayKyHopDong { get; set; }
        [Display(Name = "Giá trị quyết toán")]
        public double? GiaTriQuyetToan { get; set; }
        [ForeignKey("IDDeXuat")]
        public virtual Portal_DXHopDongXayDung Portal_DXHopDongXayDung { set; get; }
    }
}
