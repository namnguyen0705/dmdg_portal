using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Data.Models
{
    public class Portal_DXCVDonGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string DonVi { get; set; }
        public double? VatLieu { get; set; }
        public double? NhanCong { get; set; }
        public double? MayThiCong { get; set; }
        public double? DonGia { get; set; }
        public int IDChuongMuc { get; set; }
        [ForeignKey("IDChuongMuc")]
        public virtual Portal_DXCMDonGia Portal_DXCMDonGia { set; get; }
    }
}
