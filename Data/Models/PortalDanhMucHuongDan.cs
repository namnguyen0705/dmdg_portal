using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalDanhMucHuongDans")]
    public class PortalDanhMucHuongDan: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int? ParentId { set; get; }
        public int? DisplayOrder { set; get; }
        [MaxLength(256)]
        public string Ten { set; get; }
        [MaxLength(256)]
        public string GhiChu { set; get; }
        [ForeignKey("ParentId")]
        public virtual PortalDanhMucHuongDan DanhMucHuongDan { set; get; }
        public virtual ICollection<PortalHuongDan> HuongDans { set; get; }
    }
}
