using Data.Abstract.DeXuat;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class Portal_DXCongViecVatLieu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int IDDeXuat { get; set; }

        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Huyện")]
        public string Huyen { get; set; }
        [Display(Name = "Nhóm vật liệu")]
        public string NhomVatLieu { get; set; }
        [Display(Name = "Tên vật liệu")]
        public string TenVatLieu { get; set; }
        [Display(Name = "Đơn vị tính")]
        public string DonViTinh { get; set; }
        [Display(Name = "Chỉ tiêu kỹ thuật")]
        public string ChiTieuKyThuat { get; set; }
        [Display(Name = "Quy cách")]
        public string QuyCach { get; set; }
        [Display(Name = "Thương hiệu")]
        public string ThuongHieu { get; set; }
        [Display(Name = "Xuất xứ")]
        public string XuatXu { get; set; }
        [Display(Name = "Giá (chưa VAT)")]
        public double? GiaChuaVAT { get; set; }
        [Display(Name = "Giá (có VAT)")]
        public double? GiaVAT { get; set; }
        [Display(Name = "Điều kiện thương mại")]
        public string DieuKienThuongMai { get; set; }
        [Display(Name = "Vận chuyển")]
        public string VanChuyen { get; set; }
        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }

        [ForeignKey("IDDeXuat")]
        public virtual Portal_DXGiaVatLieu Portal_DXGiaVatLieu { set; get; }
    }
}
