using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("FileMauDeXuat")]
    public class FileMauDeXuat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string TapTin { get; set; }
        public string TenTapTin { get; set; }
        public int DungLuongTapTin { get; set; }
    }
}
