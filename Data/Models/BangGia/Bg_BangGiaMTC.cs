using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.BangGia
{
    [Table("Bg_BangGiaMTC")]
    public class Bg_BangGiaMTC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDBangGiaMTC { get; set; }

        public int IDMayThiCong { get; set; }

        public double? Gia { get; set; }
    }
}
