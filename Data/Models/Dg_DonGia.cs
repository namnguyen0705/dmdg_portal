using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_DonGia")]
    public class Dg_DonGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDonGia { get; set; }

        public int? IDTinh { get; set; }
        public int? IDTinhCu { get; set; }

        public int? IDDinhMuc { get; set; }

        public int? IDBangGia { get; set; }

        public int? IDLoaiDonGia { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public bool? TheoMau { get; set; }
    }
}
