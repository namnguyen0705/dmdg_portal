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
    [Table("PortalLinkWebs")]
    public class PortalLinkWeb: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(256)]
        public string Name { set; get; }
        [MaxLength(256)]
        public string Url { set; get; }
        public int? DisplayOrder { set; get; }
        public string Description { set; get; }
        public int TypeLink { set; get; }
        [MaxLength(256)] 
        public string Image { set; get; }
        public DateTime? ThoiGianDang { set; get; }
        public DateTime? ThoiGianHetHan { set; get; }
    }
}
