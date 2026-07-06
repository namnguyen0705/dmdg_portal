using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_DonGiaCongBoCSDL")]
    public class Dg_DonGiaCongBoCSDL
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDonGia { get; set; }
        public int? IDThayTheDonGia { get; set; }
        public int? IDTinh { get; set; }
        public int? IDDinhMuc { get; set; }
        public int? IDBangGia { get; set; }
        public int? IDLoaiDonGia { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string MoTa { get; set; }
        public bool? TheoMau { get; set; }
        public string SoQuyetDinh { get; set; }
        public DateTime? NgayBanHanh { get; set; }
        public DateTime? NgayHieuLuc { get; set; }
        public bool? IsPublic { get; set; }
        public string Coquanbanhanh { get; set; }
        public int Totalrow { get; set; }
        public string TapTin { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string TrichYeu { get; set; }
        public string NguoiKy { get; set; }
        public string NguoiTao { get; set; }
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
        [ForeignKey("IDThayTheDonGia")]
        public virtual Dg_DonGiaCongBoCSDL ThayTheDonGia { get; set; }
    }
}
