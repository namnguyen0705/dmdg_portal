namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_dexuat_3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DeXuatChiSoGia", "Ten", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatDonGia", "Ten", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatCaMayVaTBTC", "Ten", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatGIaNhanCong", "Ten", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatSuatVonDauTu", "Ten", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatGiaVatLieu", "Ten", c => c.String(nullable: false, maxLength: 256));
            DropColumn("dbo.Portal_DeXuatChiSoGia", "TenChiSoGia");
            DropColumn("dbo.Portal_DeXuatDonGia", "TenDonGia");
            DropColumn("dbo.Portal_DeXuatCaMayVaTBTC", "TenBangGia");
            DropColumn("dbo.Portal_DeXuatGIaNhanCong", "TenBangGia");
            DropColumn("dbo.Portal_DeXuatSuatVonDauTu", "TenSuatVonDauTu");
            DropColumn("dbo.Portal_DeXuatGiaVatLieu", "TenBangGia");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Portal_DeXuatGiaVatLieu", "TenBangGia", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatSuatVonDauTu", "TenSuatVonDauTu", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatGIaNhanCong", "TenBangGia", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatCaMayVaTBTC", "TenBangGia", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatDonGia", "TenDonGia", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.Portal_DeXuatChiSoGia", "TenChiSoGia", c => c.String(nullable: false, maxLength: 256));
            DropColumn("dbo.Portal_DeXuatGiaVatLieu", "Ten");
            DropColumn("dbo.Portal_DeXuatSuatVonDauTu", "Ten");
            DropColumn("dbo.Portal_DeXuatGIaNhanCong", "Ten");
            DropColumn("dbo.Portal_DeXuatCaMayVaTBTC", "Ten");
            DropColumn("dbo.Portal_DeXuatDonGia", "Ten");
            DropColumn("dbo.Portal_DeXuatChiSoGia", "Ten");
        }
    }
}
