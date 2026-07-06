namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_dexuat_dongia_maythicong : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_CongViecDonGia", "CongTac", c => c.String());
            AddColumn("dbo.Portal_CongViecDonGia", "VatLieu", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecDonGia", "NhanCong", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecDonGia", "May", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "MayVaThietBiThiCong", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "KhauHao", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "SuaChua", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiKhac", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "NhanCongDkMay", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "CPNhienLieuNangLuong", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiTienLuong", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TongSo", c => c.Double(nullable: false));
            DropColumn("dbo.Portal_CongViecDonGia", "Vung");
            DropColumn("dbo.Portal_CongViecDonGia", "KhuVuc");
            DropColumn("dbo.Portal_CongViecDonGia", "Nhom");
            DropColumn("dbo.Portal_CongViecDonGia", "LoaiCongViec");
            DropColumn("dbo.Portal_CongViecDonGia", "CapBac");
            DropColumn("dbo.Portal_CongViecDonGia", "TrinhDo");
            DropColumn("dbo.Portal_CongViecDonGia", "DieuKienLamViec");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Vung");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "KhuVuc");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Huyen");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Nhom");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "LoaiCongViec");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "CapBac");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TrinhDo");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "DieuKienLamViec");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "DonVi");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "DonGia");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "DonGia", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "DonVi", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "DieuKienLamViec", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TrinhDo", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "CapBac", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "LoaiCongViec", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Nhom", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Huyen", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "KhuVuc", c => c.String());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Vung", c => c.String());
            AddColumn("dbo.Portal_CongViecDonGia", "DieuKienLamViec", c => c.String());
            AddColumn("dbo.Portal_CongViecDonGia", "TrinhDo", c => c.String());
            AddColumn("dbo.Portal_CongViecDonGia", "CapBac", c => c.String());
            AddColumn("dbo.Portal_CongViecDonGia", "LoaiCongViec", c => c.String());
            AddColumn("dbo.Portal_CongViecDonGia", "Nhom", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_CongViecDonGia", "KhuVuc", c => c.String());
            AddColumn("dbo.Portal_CongViecDonGia", "Vung", c => c.String());
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TongSo");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiTienLuong");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "CPNhienLieuNangLuong");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "NhanCongDkMay");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "ChiPhiKhac");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "SuaChua");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "KhauHao");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "MayVaThietBiThiCong");
            DropColumn("dbo.Portal_CongViecDonGia", "May");
            DropColumn("dbo.Portal_CongViecDonGia", "NhanCong");
            DropColumn("dbo.Portal_CongViecDonGia", "VatLieu");
            DropColumn("dbo.Portal_CongViecDonGia", "CongTac");
        }
    }
}
