using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Hp_HaoPhiCongViecDinhMucMTC")]
    public class Hp_HaoPhiCongViecDinhMucMTC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDHaoPhiCongViecDinhMucMTC { get; set; }

        public int? IDCongViecDinhMuc { get; set; }

        public int? IDMayThiCong { get; set; }

        public double? KhoiLuong { get; set; }
    }
}
