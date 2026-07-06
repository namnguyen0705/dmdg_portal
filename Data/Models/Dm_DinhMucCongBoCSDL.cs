using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dm_DinhMucCongBoCSDL")]
    public class Dm_DinhMucCongBoCSDL
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDinhMuc { get; set; }
        public int? IdThayTheDinhMuc { set; get; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string MoTa { get; set; }
        public int? IDTinh { get; set; }
        public int? IDNhomDinhMuc { get; set; }
        public string TinhThanh { set; get; }
        public string LoaiDinhMuc { get; set; }
        public int? IDBangVatLieu { get; set; }
        public int? IDBangNhanCong { get; set; }
        public int? IDBangMayThiCong { get; set; }
        public int? IDNhomVatLieuToHop { get; set; }
        public string SoHieu { get; set; }
        public DateTime? NgayBanHanh { get; set; }
        public DateTime? NgayHieuLuc { get; set; }
        public bool IsPublic { get; set; }
        public int Totalrow { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string TapTin { get; set; }
        public string NguoiTao { get; set; }
        public string TrichYeu { get; set; }
        public int? LoaiDinhMucINT { get; set; }
        public string NguoiKy { get; set; }
        public bool HieuLuc { get; set; }
        public string TenTapTin { get; set; }
        public int DungLuongTapTin { get; set; }
        public int? IdDonViBanHanh { get; set; }
        public int? HieuLucNew { get; set; }
        public string CompletedBy { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string PublicBy { set; get; }
        public DateTime? PublicDate { set; get; }
        public string CompletedName { set; get; }
        public string PublicName { set; get; }
        [ForeignKey("IdThayTheDinhMuc")]
        public virtual Dm_DinhMucCongBoCSDL ThayTheDinhMuc { get; set; }
    }
}
