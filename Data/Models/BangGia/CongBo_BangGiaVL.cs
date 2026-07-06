using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.BangGia
{
    [Table("CongBo_BangGiaVL")]
    public class CongBo_BangGiaVL
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDBangGia { get; set; }
        public string Ten { get; set; }
        public string SoQD { get; set; }
        public DateTime? NgayBanHanh { get; set; }
        public DateTime? NgayHieuLuc { get; set; }
        public string TinhThanh { get; set; }
        public string LoaiBangGia { get; set; }
        public bool? IsPublic { get; set; }
        public bool? ConHieuLuc { get; set; }
        public int Totalrow { get; set; }
        public int? IDTinh { get; set; }
        public int IDLoaiBangGia { get; set; }
        public string TapTin { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string MoTa { get; set; }
        public string TrichYeu { get; set; }
        public string NguoiKy { get; set; }
        public string NguoiTao { get; set; }
        public string TenTapTin { get; set; }
        public int DungLuongTapTin { get; set; }
        public int? TongFile { get; set; }
        public int? IdDonViBanHanh { get; set; }
        public int? HieuLucNew { get; set; }
        public string CompletedBy { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string PublicBy { set; get; }
        public DateTime? PublicDate { set; get; }
        public string CompletedName { set; get; }
        public string PublicName { set; get; }
    }
}
