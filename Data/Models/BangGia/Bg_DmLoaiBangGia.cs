using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.BangGia
{
    [Table("Bg_DmLoaiBangGia")]
    public class Bg_DmLoaiBangGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDLoaiBangGia { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }
    }
}
