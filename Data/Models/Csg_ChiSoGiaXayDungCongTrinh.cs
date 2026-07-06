using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Csg_ChiSoGiaXayDungCongTrinh")]
    public class Csg_ChiSoGiaXayDungCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDChiSoGiaXayDungCongTrinh { get; set; }

        public int? IDCongTrinh { get; set; }

        public double? ChiSoGiaXD { get; set; }

        public double? ChiSoGiaVLNCMTC { get; set; }

        public double? ChiSoGiaPhanXD { get; set; }

        public double? ChiSoGiaLoaiVatLieu { get; set; }
    }
}
