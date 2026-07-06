using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("PortalDocumentThayThes")]
    public class PortalDocumentThayThe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdVanBan { get; set; }
        public int IdVanBanThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }
}
