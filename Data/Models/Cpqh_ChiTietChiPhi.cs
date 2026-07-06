using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Cpqh_ChiTietChiPhi")]
    public class Cpqh_ChiTietChiPhi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDChiTietChiPhi { get; set; }

        public int IDQuyMo { get; set; }

        public double? DinhMucChiPhi { get; set; }

        public string MoTa { get; set; }

        public int? IDChiPhi { get; set; }
    }
}
