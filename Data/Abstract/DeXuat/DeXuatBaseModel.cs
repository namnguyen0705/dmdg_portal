using Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Abstract.DeXuat
{
    public abstract class DeXuatBaseModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int? IdCoQuanBanHanh { get; set; }
        //[ForeignKey("IdCoQuanBanHanh")]
        //public virtual PortalCoQuanBanHanh CoQuanBanHanh { set; get; }
        //[Required(ErrorMessage = "Vui lòng nhập ngày tháng văn bản")]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy}")]
        public DateTime? NgayThangVanBan { get; set; }
        //[Required(ErrorMessage = "Vui lòng nhập số hiệu văn bản")]
        [MaxLength(256, ErrorMessage = "Số hiệu văn bản không quá 256 ký tự")]
        public string SoHieuVanBan { get; set; }
        public int IdHieuLucDinhMuc { get; set; }
        [ForeignKey("IdHieuLucDinhMuc")]
        public virtual Portal_DanhMucHieuLucDinhMuc Portal_DanhMucHieuLucDinhMuc { set; get; }
        public int IdTrangThaiDinhMuc { get; set; }
        [ForeignKey("IdTrangThaiDinhMuc")]
        public virtual Portal_DanhMucTrangThaiDinhMuc Portal_DanhMucTrangThaiDinhMuc { set; get; }
        public DateTime? CreatedDate { set; get; }
        [MaxLength(256)]
        public string CreatedBy { set; get; }
        public DateTime? HieuLuc { set; get; }
        public DateTime? UpdatedDate { set; get; }

        [MaxLength(256)]
        public string UpdatedBy { set; get; }
        [Required(ErrorMessage = "Vui lòng nhập tên đề xuất")]
        [MaxLength(256, ErrorMessage = "Tên đề xuất không quá 256 ký tự")]
        public string Ten { get; set; }
        public string DuongDanFile { get; set; }
        [NotMapped]
        public List<Portal_FileDeXuat> ListFile { get; set; }

        public void UpdateDate()
        {
            if (this.CreatedDate.HasValue) this.UpdatedDate = DateTime.Now;
            else this.CreatedDate = DateTime.Now;
        }
    }
}
