using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Mtc_MayThiCong")]
    public class Mtc_MayThiCong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDMayThiCong { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string DonViTinh { get; set; }

        public int? IDNhomMayThiCong { get; set; }

        public int? IDBangMayThiCong { get; set; }

        public string MoTa { get; set; }
    }
}
