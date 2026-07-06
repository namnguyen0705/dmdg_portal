using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Cpqlda_CapCongTrinh")]
    public class Cpqlda_CapCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDCapCongTrinh { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDParent { get; set; }
    }
}
