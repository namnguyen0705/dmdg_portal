using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Common.Enums;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalGTTTiepNhans")]
    public class PortalGTTTiepNhan : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [Required]
        public string Name { set; get; }
        public string Content { set; get; }
        public string FilePath { set; get; }
        public int? TrangThai { set; get; }
        public DateTime? ThoiDiemBaoGia { set; get; }
        public DateTime? ThoiHanBaoGia { set; get; }
        public virtual ICollection<PortalGTTNhom> PortalGTTNhoms { get; set; }
        public string DiaDiemBaoGia { get; set; }

        [MaxLength(256)]
        public string ToChucBaoGia { set; get; }
        public string Avatar { get; set; }
    }
}