using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Cpqlda_ChiPhiChiTiet")]
    public class Cpqlda_ChiPhiChiTiet
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDChiPhiChiTiet { get; set; }

        public int? IDLoaiCongTrinh { get; set; }

        public int? IDLoaiChiPhi { get; set; }

        public int? IDCapCongTrinh { get; set; }

        public double? TyLe { get; set; }

        public string MoTa { get; set; }

        public int? IDChiPhi { get; set; }
    }
}
