using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Cpqlda_ChiPhi")]
    public class Cpqlda_ChiPhi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDChiPhi { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string MoTa { get; set; }

        public int? IDChuongMucDinhMuc { get; set; }
    }
}
