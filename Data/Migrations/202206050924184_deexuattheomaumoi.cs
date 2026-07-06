namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class deexuattheomaumoi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "Huyen", c => c.String());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "DinhMucTieuHaoNhienLieuNangLuong", c => c.String());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "ChiNhanCongDieuKhienMay", c => c.Double());
            AddColumn("dbo.Portal_DXCongViecNhanCong", "HeSoCapBac", c => c.String());
            AddColumn("dbo.Portal_DXCongViecVatLieu", "GhiChu", c => c.Double());
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuSoTieuHao");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhanCongSoTieuHao");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "ChiPhiTienLuong");
            DropColumn("dbo.Portal_DXCongViecNhanCong", "LoaiCongViec");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Portal_DXCongViecNhanCong", "LoaiCongViec", c => c.String());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "ChiPhiTienLuong", c => c.Double());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhanCongSoTieuHao", c => c.Double());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuSoTieuHao", c => c.Double());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong", c => c.String());
            DropColumn("dbo.Portal_DXCongViecVatLieu", "GhiChu");
            DropColumn("dbo.Portal_DXCongViecNhanCong", "HeSoCapBac");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "ChiNhanCongDieuKhienMay");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "DinhMucTieuHaoNhienLieuNangLuong");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "Huyen");
        }
    }
}
