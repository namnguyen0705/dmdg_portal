using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Vl_HaoPhiVatLieuToHop")]
    public class Vl_HaoPhiVatLieuToHop
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDHaoPhiVLTH { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDVatLieuToHop { get; set; }

        public int? IDVatLieu { get; set; }

        public double? KhoiLuong { get; set; }

        public string MoTa { get; set; }
    }
}
