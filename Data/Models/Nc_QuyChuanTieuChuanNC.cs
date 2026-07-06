using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Nc_QuyChuanTieuChuanNC")]
    public class Nc_QuyChuanTieuChuanNC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDQuyChuanTieuChuanNC { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string MoTa { get; set; }

        public int IDBangNhanCong { get; set; }
    }
}
