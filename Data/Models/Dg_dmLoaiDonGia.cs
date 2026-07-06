using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_dmLoaiDonGia")]
    public class Dg_dmLoaiDonGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDLoaiDonGia { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }
    }
}
