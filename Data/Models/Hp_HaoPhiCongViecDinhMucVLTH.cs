using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Hp_HaoPhiCongViecDinhMucVLTH")]
    public class Hp_HaoPhiCongViecDinhMucVLTH
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDHaoPhiCongViecDinhMucVLTH { get; set; }

        public int? IDCongViecDinhMuc { get; set; }

        public int? IDVatLieuToHop { get; set; }

        public double? KhoiLuong { get; set; }
    }
}
