using Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Data.Abstract
{
    public abstract class Portal_CongViecDinhMuc: Portal_CongViecDinhMucBase
    {    
        [MaxLength(500)]
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [MaxLength(500)]
        [Display(Name = "Loại công trình")]
        public string LoaiCongTrinh { get; set; }
        [MaxLength(500)]
        [Display(Name = "Nhóm công trình")]
        public string NhomCongTrinh { get; set; }
        [MaxLength(500)]
        [Display(Name = "Đơn vị tính")]
        public string DonViTinh { get; set; }
        [MaxLength(500)]
        [Display(Name = "Đơn vị")]
        public string DonVi { get; set; }
        [Display(Name = "Khối lượng")]
        public double? KhoiLuong { get; set; }
        [MaxLength(500)]
        [Display(Name = "Công nghệ")]
        public string CongNghe { get; set; }
        [MaxLength(500)]
        [Display(Name = "Thông số kỹ thuật")]
        public string ThongSoKyThuat { get; set; }
        [MaxLength(500)]
        [Display(Name = "Hạng mục, bộ phận kết cấu công trình")]
        public string HangMucBoPhanKetCau { get; set; }
        [MaxLength(500)]
        [Display(Name = "Công tác xây dựng")]
        public string CongTacXayDung { get; set; }
    }

    public abstract class Portal_CongViecDinhMucBase:IAuditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdDinhMuc { get; set; }
        [ForeignKey("IdDinhMuc")]
        public virtual Portal_DinhMuc DinhMuc { get; set; }

        public int? Order { get; set; }
    }
}
