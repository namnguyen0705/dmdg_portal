using Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalDocumentViewModel
    {
        public int Id { set; get; }
        public int? IdCategory { set; get; }
        public int? IdCoQuanBanHanh { set; get; }
        public int? IdThayTheVanBan { set; get; }
        [Required]
        public string Name { set; get; }
        public string Code { set; get; }
        public string DateIssued { set; get; }
        public string Signer { set; get; }
        public string AgencyIssued { set; get; }
        public string EffectiveDate { set; get; }
        [Required]
        [Column(TypeName = "varchar")]
        public string Alias { set; get; }

        [MaxLength(256)]
        public string FilePath { set; get; }

        public string Description { set; get; }

        public string Content { set; get; }
        public string Source { set; get; }
        public bool Status { set; get; }
        public int TinhTrang { set; get; }
        public DateTime? CreatedDate { set; get; }
        public PortalCoQuanBanHanhViewModel CoQuanBanHanh { set; get; }
        public PortalDocumentCategoryViewModel DocumentCategory { set; get; }
        public PortalDocumentViewModel ThayTheVanban { set; get; }
        public string ToChucCaNhan { get; set; }

        public string PublicBy { set; get; }
        public string NguoiTao { set; get; }
        public string NguoiDuyet { set; get; }
        public DateTime? PublicDate { set; get; }
    }
}