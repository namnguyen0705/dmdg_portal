namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NguoiDeXuatSangThamKhao : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DXChiSoGia", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXChiSoGia", "ThamKhaoDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXDinhMuc", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXDinhMuc", "ThamKhaoDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXDonGia", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXDonGia", "ThamKhaoDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXGiaMayThiCong", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXGiaMayThiCong", "ThamKhaoDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXHopDongXayDung", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXHopDongXayDung", "ThamKhaoDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXGiaNhanCong", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXGiaNhanCong", "ThamKhaoDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXGiaVatLieu", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXGiaVatLieu", "ThamKhaoDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXSuatVonDauTu", "ThamKhaoBy", c => c.String());
            AddColumn("dbo.Portal_DXSuatVonDauTu", "ThamKhaoDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DXSuatVonDauTu", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXSuatVonDauTu", "ThamKhaoBy");
            DropColumn("dbo.Portal_DXGiaVatLieu", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXGiaVatLieu", "ThamKhaoBy");
            DropColumn("dbo.Portal_DXGiaNhanCong", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXGiaNhanCong", "ThamKhaoBy");
            DropColumn("dbo.Portal_DXHopDongXayDung", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXHopDongXayDung", "ThamKhaoBy");
            DropColumn("dbo.Portal_DXGiaMayThiCong", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXGiaMayThiCong", "ThamKhaoBy");
            DropColumn("dbo.Portal_DXDonGia", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXDonGia", "ThamKhaoBy");
            DropColumn("dbo.Portal_DXDinhMuc", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXDinhMuc", "ThamKhaoBy");
            DropColumn("dbo.Portal_DXChiSoGia", "ThamKhaoDate");
            DropColumn("dbo.Portal_DXChiSoGia", "ThamKhaoBy");
        }
    }
}
