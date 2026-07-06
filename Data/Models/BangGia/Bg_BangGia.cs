using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models.BangGia
{
    [Table("Bg_BangGia")]
    public class Bg_BangGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDBangGia { get; set; }

        public int? IDTinh { get; set; }
        public int? IDTinhCu { get; set; }

        public int? IDLoaiBangGia { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDBangVatLieu { get; set; }

        public int? IDBangNhanCong { get; set; }

        public int? IDBangMayThiCong { get; set; }

        public string MoTa { get; set; }

    }
}
