using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Vl_VatLieuToHop")]
    public class Vl_VatLieuToHop
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDVatLieuToHop { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string DonViTinh { get; set; }

        public int? IDNhomVatLieuToHop { get; set; }

        public string MoTa { get; set; }
    }
}
