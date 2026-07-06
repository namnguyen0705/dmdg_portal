using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Hp_HaoPhiCongViecDinhMucNC")]
    public class Hp_HaoPhiCongViecDinhMucNC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDHaoPhiCongViecDinhMucNC { get; set; }

        public int? IDCongViecDinhMuc { get; set; }

        public int? IDNhanCong { get; set; }

        public double? KhoiLuong { get; set; }
    }
}
