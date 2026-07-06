using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_CongViecDinhMucVatLieu: Portal_CongViecDinhMuc
    {
        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual Portal_CongViecDinhMucVatLieu Parent { get; set; }
        [MaxLength(500)]
        [Display(Name = "Vật liệu sử dụng")]
        public string VatLieuXayDung { get; set; }
    }
}
