using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Svdt_dmNhomCongTrinh")]
    public class Svdt_dmNhomCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDNhomCongTrinh { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDLoaiCongTrinh { get; set; }
    }
}
