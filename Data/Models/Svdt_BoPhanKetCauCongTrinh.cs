using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Svdt_BoPhanKetCauCongTrinh")]
    public class Svdt_BoPhanKetCauCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDBoPhanKetCauCongTrinh { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDDuLieuBoPhanKetCauCongTrinh { get; set; }

        public int? IDCongTrinh { get; set; }

        public string MoTa { get; set; }
    }
}
