using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Nc_NhanCong")]
    public class Nc_NhanCong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDNhanCong { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string DonViTinh { get; set; }

        public int IDNhomNhanCong { get; set; }

        public int IDBangNhanCong { get; set; }

        public string MoTa { get; set; }
    }
}
