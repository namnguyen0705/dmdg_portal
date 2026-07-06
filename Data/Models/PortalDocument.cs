using System;
using Data.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    [Table("PortalDocuments")]
    public class PortalDocument: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int? IdCategory { set; get; }
        public int? IdCoQuanBanHanh { set; get; }
        public int? IdThayTheVanBan { set; get; }
        [Required]
        public string Name { set; get; }
        public string Code { set; get; }
        public DateTime? DateIssued { set; get; }
        public string Signer { set; get; }
        public string AgencyIssued { set; get; }
        public DateTime? EffectiveDate { set; get; }

        public DateTime? PublicDate { set; get; }
        [MaxLength(256)]
        public string PublicBy { set; get; }

        [Required]
        [Column(TypeName = "varchar")]
        public string Alias { set; get; }

        public string FilePath { set; get; }
        public string Description { set; get; }

        public string Content { set; get; }
        public string Source { set; get; }
        public int TinhTrang { set; get; }
        [ForeignKey("IdCategory")]
        public virtual PortalDocumentCategory DocumentCategory { set; get; }
        [ForeignKey("IdCoQuanBanHanh")]
        public virtual PortalCoQuanBanHanh CoQuanBanHanh { set; get; }
        [ForeignKey("IdThayTheVanBan")]
        public virtual PortalDocument ThayTheVanban { set; get; }
        public string ToChucCaNhan { get; set; }
    }
}
