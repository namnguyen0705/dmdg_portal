namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIDTinhCu : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bg_BangGia", "IDTinhCu", c => c.Int());
            AddColumn("dbo.Dg_DonGia", "IDTinhCu", c => c.Int());
            AddColumn("dbo.Dm_DinhMuc", "IDTinhCu", c => c.Int());
            AddColumn("dbo.DuAnCongTrinhs", "IdTinhCu", c => c.Int());
            AddColumn("dbo.Portal_DXGiaMayThiCong", "IdTinhCu", c => c.Int());
            AddColumn("dbo.Portal_DXGiaNhanCong", "IdTinhCu", c => c.Int());
            AddColumn("dbo.Portal_DXGiaVatLieu", "IdTinhCu", c => c.Int());
            AddColumn("dbo.Svdt_SuatVonDauTuBPKCCongTrinh", "IDTinhCu", c => c.Int());
            AddColumn("dbo.Svdt_SuatVonDauTuCongTrinh", "IDTinhCu", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Svdt_SuatVonDauTuCongTrinh", "IDTinhCu");
            DropColumn("dbo.Svdt_SuatVonDauTuBPKCCongTrinh", "IDTinhCu");
            DropColumn("dbo.Portal_DXGiaVatLieu", "IdTinhCu");
            DropColumn("dbo.Portal_DXGiaNhanCong", "IdTinhCu");
            DropColumn("dbo.Portal_DXGiaMayThiCong", "IdTinhCu");
            DropColumn("dbo.DuAnCongTrinhs", "IdTinhCu");
            DropColumn("dbo.Dm_DinhMuc", "IDTinhCu");
            DropColumn("dbo.Dg_DonGia", "IDTinhCu");
            DropColumn("dbo.Bg_BangGia", "IDTinhCu");
        }
    }
}
