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
    [Table("PortalHuongDans")]
    public class PortalHuongDan: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int? IdDanhMuc { set; get; }
        public int? DisplayOrder { set; get; }
        [MaxLength(256)]
        public string TenHuongDan { set; get; }
        public string NoiDung { set; get; }
        [ForeignKey("IdDanhMuc")]
        public virtual PortalDanhMucHuongDan DanhMucHuongDan { set; get; }
    }
}
