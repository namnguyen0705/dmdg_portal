using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("PortalDocumentTapTin")]
    public class Portal_DocumentTapTin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdDocument { get; set; }
        public int IdTapTin { get; set; }
        public int IdFolder { get; set; }
        public string Name { get; set; }
        public string FilePath { get; set; }
    }
}
