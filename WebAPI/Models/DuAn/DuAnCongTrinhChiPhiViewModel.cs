using Common.Enums;

namespace WebAPI.Models
{
    public class DuAnCongTrinhChiPhiViewModel
    {
        public int Id { set; get; }
        public int IdDuAn { set; get; }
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
