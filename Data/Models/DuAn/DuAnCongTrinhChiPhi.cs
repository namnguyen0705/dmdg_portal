using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Common.Enums;
using Data.Abstract;

namespace Data.Models
{
    [Table("DuAnCongTrinhChiPhis")]
    public class DuAnCongTrinhChiPhi: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int IdDuAn { set; get; }
        [ForeignKey("IdDuAn")]
        public virtual DuAnCongTrinh DuAnCongTrinh { get; set; }
        public string NoiDung { set; get; }
        public double? GiaTriTruocThue { get; set; }
        public double? ThueGTGT { get; set; }
        public double? GiaTriSauThue { get; set; }
        public double? GiaTriLapDatTruocThue { get; set; }
        public double? ThueLapDatGTGT { get; set; }
        public double? GiaTriLapDatSauThue { get; set; }
        public DuAnLoaiChiPhi LoaiChiPhi { get; set; }
    }
}
