using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Data.Models
{
    public class Portal_DXGiaMayThiCong : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập Tên")]
        [MaxLength(256,ErrorMessage = "Tên định mức không quá 256 ký tự")]
        public string Ten { get; set; }
        public string SoBanHanh { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? NgayBanHanh { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? HieuLuc { get; set; }

        public string DuongDanFile { get; set; }
        public string DuongDanFileEx { get; set; }
        public int IdCoQuanBanHanh { get; set; }
        public string TenCoQuanBanHanh { get; set; }
        public int IdHieuLucDinhMuc { get; set; }
        public int IdTrangThai { get; set; }

        [ForeignKey("IdTrangThai")]
        public virtual Portal_DanhMucTrangThaiDinhMuc Portal_DanhMucTrangThaiDinhMuc { set; get; }

        [NotMapped]
        public HttpPostedFileBase FileImport { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileImportEx { get; set; }
        [NotMapped]
        public List<Portal_DXGiaMayThiCongTapTins> ListFile { get; set; }
        public bool DaImportFile { get; set; }

        public int? IdTinh { get; set; }
        public int? IdTinhCu { get; set; }
        public int? Nam { get; set; }
        public int? ThangQuy { get; set; }

        public string ThamKhaoBy { get; set; }
        public DateTime? ThamKhaoDate { get; set; }
    }
}
