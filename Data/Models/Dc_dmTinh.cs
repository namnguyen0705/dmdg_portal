using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dc_dmTinh")]
    public class Dc_dmTinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDTinh { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }
        public int IsTinh { get; set; }

        public int? IdDanhMucKhuVuc { get; set; }
    }
}
