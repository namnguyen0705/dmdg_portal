using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Cpqlda_DinhMuc")]
    public class Cpqlda_DinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDinhMuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string MoTa { get; set; }

        public int? IDTInh { get; set; }

        public string SoHieu { get; set; }

        public DateTime? NgayBanHanh { get; set; }
    }
}
