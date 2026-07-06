using Data.Abstract.DeXuat;
using Data.Enum;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web.DeXuat
{
    public class DeXuatViewModel
    {
        public int? IdCoQuanBanHanh { get; set; }
        public string TenCoQuanBanHanh { get; set; }
        public string Ten { get; set; }
        public string DuongDanFile { get; set; }
        public int IdHieuLucDinhMuc { get; set; }
        public DateTime? NgayThangVanBan { get; set; }
        public string SoHieuVanBan { get; set; }
        public int IdTrangThaiDinhMuc { get; set; }
        public int Id { get; set; }
        public ELoaiDeXuat? LoaiDeXuat { get; set; }
        public int IdLoaiDeXuat { get; set; }
        public DateTime? HieuLuc { get; set; }

        public ICollection<Portal_CongViecHopDongXayDung> CongViecHopDongs { get; set; }
        public ICollection<Portal_CongViecSuatVonDauTu> CongViecSuatVons { get; set; }
        public ICollection<Portal_CongViecVatLieu> CongViecVatLieus { get; set; }
        public ICollection<Portal_CongViecNhanCong> CongViecs { get; set; }
        public ICollection<Portal_CongViecDonGia> CongViecDonGias { get; set; }
        public ICollection<Portal_CongViecChiSoGia> CongViecChiSoGias { get; set; }
        public ICollection<Portal_CongViecGiaCaMayVaTBTC> CongViecCaMays { get; set; }
    }
}