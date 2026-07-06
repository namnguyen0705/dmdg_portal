using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Abstract;

namespace Data.Models
{
    public class PortalCoQuanBanHanh: Auditable
    {
        public int Id { set; get; }
        [Required]
        [MaxLength(256)]    
        public string TenCoQuan { set; get; }
        public string Ma { get; set; }
        [MaxLength(256)]
        public string DiaChi { set; get; }
        [MaxLength(256)]
        public string DienThoai { set; get; }
        public int? DisplayOrder { set; get; }
        [MaxLength(256)]
        public string Email { set; get; }
        [MaxLength(256)]
        public string GhiChu { set; get; }

        public List<PortalCoQuanLoai> ListLoaiVanBans { get; set; }
    }
}
