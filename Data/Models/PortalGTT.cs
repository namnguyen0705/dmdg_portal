using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Common.Enums;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalGTTs")]
    public class PortalGTT : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        [Required]
        public string Name { set; get; }

        [Required]
        [Column(TypeName = "varchar")]
        public string Alias { set; get; }
        public int Order { set; get; }
        public string SoHieu { set; get; }
        public string Image { set; get; }
        public string Description { set; get; }
        public string Content { set; get; }
        public string DonViBaoGia { set; get; }
        public DateTime? NgayBanHanh { set; get; }
        public DateTime? ThoiDiemBaoGia { set; get; }
        public DateTime? ThoiHanBaoGia { set; get; }
        public int? IdCoQuanBanHanh { get; set; }
        [MaxLength(256)]
        public string ToChucBaoGia { set; get; }
        public bool? HomeFlag { set; get; }
        public bool? HotFlag { set; get; }
        public int? ViewCount { set; get; }
        public string FilePath { set; get; }
        public HienThiEnum? HienThi { set; get; }
        public virtual ICollection<PortalGTTNhom> PortalGTTNhoms { get; set; }
        public string AvatarDonVi { get; set; }
    }
}