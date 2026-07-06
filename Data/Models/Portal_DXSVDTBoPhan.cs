using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class Portal_DXSVDTBoPhan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdLoaiCongTrinh { get; set; }
        public string MaHieu { get; set; }
        public string BoPhanKetCau { get; set; }
        public string DonVi { get; set; }
        public double? GiaBoPhanKetCau { get; set; }

        [ForeignKey("IdLoaiCongTrinh")]
        public virtual Portal_DXSVDTLoaiCongTrinh Portal_DXSVDTLoaiCongTrinh { set; get; }
    }
}
