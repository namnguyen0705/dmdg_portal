namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeXuatHieuLuc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DeXuatCaMayVaTBTC", "HieuLuc", c => c.DateTime());
            AddColumn("dbo.Portal_DeXuatChiSoGia", "HieuLuc", c => c.DateTime());
            AddColumn("dbo.Portal_DeXuatDonGia", "HieuLuc", c => c.DateTime());
            AddColumn("dbo.Portal_DeXuatGIaNhanCong", "HieuLuc", c => c.DateTime());
            AddColumn("dbo.Portal_DeXuatQuanLyHopDongXayDung", "HieuLuc", c => c.DateTime());
            AddColumn("dbo.Portal_DeXuatSuatVonDauTu", "HieuLuc", c => c.DateTime());
            AddColumn("dbo.Portal_DeXuatGiaVatLieu", "HieuLuc", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DeXuatGiaVatLieu", "HieuLuc");
            DropColumn("dbo.Portal_DeXuatSuatVonDauTu", "HieuLuc");
            DropColumn("dbo.Portal_DeXuatQuanLyHopDongXayDung", "HieuLuc");
            DropColumn("dbo.Portal_DeXuatGIaNhanCong", "HieuLuc");
            DropColumn("dbo.Portal_DeXuatDonGia", "HieuLuc");
            DropColumn("dbo.Portal_DeXuatChiSoGia", "HieuLuc");
            DropColumn("dbo.Portal_DeXuatCaMayVaTBTC", "HieuLuc");
        }
    }
}
