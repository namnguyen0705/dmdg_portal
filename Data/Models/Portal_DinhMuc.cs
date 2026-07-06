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
    public class Portal_DinhMuc: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập Tên định mức")]
        [MaxLength(256,ErrorMessage = "Tên định mức không quá 256 ký tự")]
        public string TenDinhMuc { get; set; }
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
        //[ForeignKey("IdCoQuanBanHanh")]
        //public virtual PortalCoQuanBanHanh CoQuanBanHanh { set; get; }
        public int IdHieuLucDinhMuc { get; set; }
        //[ForeignKey("IdHieuLucDinhMuc")]
        //public virtual Portal_DanhMucHieuLucDinhMuc Portal_DanhMucHieuLucDinhMuc { set; get; }
        public int IdTrangThaiDinhMuc { get; set; }
        [ForeignKey("IdTrangThaiDinhMuc")]
        public virtual Portal_DanhMucTrangThaiDinhMuc Portal_DanhMucTrangThaiDinhMuc { set; get; }
        public int IdLoaiDinhMuc { get; set; }
        [ForeignKey("IdLoaiDinhMuc")]
        public virtual Portal_LoaiDinhMuc LoaiDinhMuc { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileImport { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileImportEx { get; set; }
        [NotMapped]
        public List<Portal_FileDeXuat> ListFile { get; set; }

        public bool DaImportFile { get; set; }
    }
}
