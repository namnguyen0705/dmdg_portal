namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_dexuat_add_DuongDanFile : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DeXuatChiSoGia", "DuongDanFile", c => c.String());
            AddColumn("dbo.Portal_DeXuatDonGia", "DuongDanFile", c => c.String());
            AddColumn("dbo.Portal_DeXuatCaMayVaTBTC", "DuongDanFile", c => c.String());
            AddColumn("dbo.Portal_DeXuatQuanLyHopDongXayDung", "DuongDanFile", c => c.String());
            AddColumn("dbo.Portal_DeXuatGIaNhanCong", "DuongDanFile", c => c.String());
            AddColumn("dbo.Portal_DeXuatSuatVonDauTu", "DuongDanFile", c => c.String());
            AddColumn("dbo.Portal_DeXuatGiaVatLieu", "DuongDanFile", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DeXuatGiaVatLieu", "DuongDanFile");
            DropColumn("dbo.Portal_DeXuatSuatVonDauTu", "DuongDanFile");
            DropColumn("dbo.Portal_DeXuatGIaNhanCong", "DuongDanFile");
            DropColumn("dbo.Portal_DeXuatQuanLyHopDongXayDung", "DuongDanFile");
            DropColumn("dbo.Portal_DeXuatCaMayVaTBTC", "DuongDanFile");
            DropColumn("dbo.Portal_DeXuatDonGia", "DuongDanFile");
            DropColumn("dbo.Portal_DeXuatChiSoGia", "DuongDanFile");
        }
    }
}
