using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_DonGiaVatLieu")]
    public class Dg_DonGiaVatLieu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDonGiaVatLieu { get; set; }

        public int? IDCongViecDonGia { get; set; }

        public double? DonGia { get; set; }

        public int? IDVatLieu { get; set; }

        public double? KhoiLuong { get; set; }

        public int? IDBangGiaVL { get; set; }

        public string MoTa { get; set; }
    }
}
