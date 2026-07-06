using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Hp_HaoPhiCongViecDinhMucVL")]
    public class Hp_HaoPhiCongViecDinhMucVL
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDHaoPhiCongViecDinhMucVL { get; set; }

        public int? IDCongViecDinhMuc { get; set; }

        public int? IDVatLieu { get; set; }

        public double? KhoiLuong { get; set; }
    }
}
