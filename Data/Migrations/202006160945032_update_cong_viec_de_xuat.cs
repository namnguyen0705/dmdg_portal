namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_cong_viec_de_xuat : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_CongViecChiSoGia", "ChiSoGiaSoVoiNamGoc", c => c.Double());
            AlterColumn("dbo.Portal_CongViecChiSoGia", "ChiSoGiaSoVoiCungKyNamTruoc", c => c.Double());
            AlterColumn("dbo.Portal_CongViecChiSoGia", "ChiSoGiaSoVoiQuyTruoc", c => c.Double());
            AlterColumn("dbo.Portal_CongViecChiSoGia", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecDinhMuc_DuToanXayDung", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecDinhMuc_NSLD", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecDinhMucVatLieu", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecDonGia", "VatLieu", c => c.Double());
            AlterColumn("dbo.Portal_CongViecDonGia", "NhanCong", c => c.Double());
            AlterColumn("dbo.Portal_CongViecDonGia", "May", c => c.Double());
            AlterColumn("dbo.Portal_CongViecDonGia", "DonGia", c => c.Double());
            AlterColumn("dbo.Portal_CongViecDonGia", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "KhauHao", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "SuaChua", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiKhac", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "NhanCongDkMay", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "CPNhienLieuNangLuong", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiTienLuong", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TongSo", c => c.Double());
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "TongMucDauTu", c => c.Double());
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaGoiThau", c => c.Double());
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaTrungThau", c => c.Double());
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaTriHopDong", c => c.Double());
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaTriQuyetToan", c => c.Double());
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecNhanCong", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecSuatVonDauTu", "ChiPhiXayDung", c => c.Double());
            AlterColumn("dbo.Portal_CongViecSuatVonDauTu", "ChiPhiThietBi", c => c.Double());
            AlterColumn("dbo.Portal_CongViecSuatVonDauTu", "Order", c => c.Int());
            AlterColumn("dbo.Portal_CongViecVatLieu", "Order", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_CongViecVatLieu", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecSuatVonDauTu", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecSuatVonDauTu", "ChiPhiThietBi", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecSuatVonDauTu", "ChiPhiXayDung", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecNhanCong", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaTriQuyetToan", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaTriHopDong", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaTrungThau", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "GiaGoiThau", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecHopDongXayDung", "TongMucDauTu", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TongSo", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiTienLuong", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "CPNhienLieuNangLuong", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "NhanCongDkMay", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiKhac", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "SuaChua", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "KhauHao", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecDonGia", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecDonGia", "DonGia", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecDonGia", "May", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecDonGia", "NhanCong", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecDonGia", "VatLieu", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecDinhMucVatLieu", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecDinhMuc_NSLD", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecDinhMuc_DuToanXayDung", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecChiSoGia", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_CongViecChiSoGia", "ChiSoGiaSoVoiQuyTruoc", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecChiSoGia", "ChiSoGiaSoVoiCungKyNamTruoc", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecChiSoGia", "ChiSoGiaSoVoiNamGoc", c => c.Double(nullable: false));
        }
    }
}
