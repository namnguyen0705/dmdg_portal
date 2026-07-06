using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.BangGia
{
    [Table("Bg_BangGiaNC")]
    public class Bg_BangGiaNC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDBangGiaNC { get; set; }

        public int IDNhanCong { get; set; }

        public double? Gia { get; set; }
    }
}
