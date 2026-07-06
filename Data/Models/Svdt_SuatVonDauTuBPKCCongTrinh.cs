using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Svdt_SuatVonDauTuBPKCCongTrinh")]
    public class Svdt_SuatVonDauTuBPKCCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDSuatVonDauTuBPKCCongTrinh { get; set; }

        public int IDBoPhanKetCauCongTrinh { get; set; }

        public double? GiaBoPhanKetCau { get; set; }

        public double? ChiPhiXayDung { get; set; }

        public double? ChiPhiThietBi { get; set; }

        public int? IDCongTrinh { get; set; }

        public int? IDTinh { get; set; }
        public int? IDTinhCu { get; set; }
    }
}
