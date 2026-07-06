using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_dmChuongMucDonGia")]
    public class Dg_dmChuongMucDonGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDChuongMucDonGia { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDDonGia { get; set; }

        public string MoTa { get; set; }
    }
}
