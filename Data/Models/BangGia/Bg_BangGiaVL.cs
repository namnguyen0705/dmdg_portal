using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.BangGia
{
    [Table("Bg_BangGiaVL")]
    public class Bg_BangGiaVL
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDBangGiaVL { get; set; }

        public int IDVatLieu { get; set; }

        public double? Gia { get; set; }
    }
}
