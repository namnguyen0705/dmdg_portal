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
    public class Portal_DXHPDinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Ten { get; set; }
        public string DonVi { get; set; }
        public double? KhoiLuong { get; set; }
        public int LoaiHaoPhi { get; set; } // 1-VL 2-NC 3-MTC
        public int IDCongViec { get; set; }
        [ForeignKey("IDCongViec")]
        public virtual Portal_DXCVDinhMuc Portal_DXCVDinhMuc { set; get; }
    }
}
