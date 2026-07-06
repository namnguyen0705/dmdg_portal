namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeXuatBangGia : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DXGiaMayThiCong", "IdTinh", c => c.Int());
            AddColumn("dbo.Portal_DXGiaMayThiCong", "Nam", c => c.Int());
            AddColumn("dbo.Portal_DXGiaMayThiCong", "ThangQuy", c => c.Int());
            AddColumn("dbo.Portal_DXGiaNhanCong", "IdTinh", c => c.Int());
            AddColumn("dbo.Portal_DXGiaNhanCong", "Nam", c => c.Int());
            AddColumn("dbo.Portal_DXGiaNhanCong", "ThangQuy", c => c.Int());
            AddColumn("dbo.Portal_DXGiaVatLieu", "IdTinh", c => c.Int());
            AddColumn("dbo.Portal_DXGiaVatLieu", "Nam", c => c.Int());
            AddColumn("dbo.Portal_DXGiaVatLieu", "ThangQuy", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DXGiaVatLieu", "ThangQuy");
            DropColumn("dbo.Portal_DXGiaVatLieu", "Nam");
            DropColumn("dbo.Portal_DXGiaVatLieu", "IdTinh");
            DropColumn("dbo.Portal_DXGiaNhanCong", "ThangQuy");
            DropColumn("dbo.Portal_DXGiaNhanCong", "Nam");
            DropColumn("dbo.Portal_DXGiaNhanCong", "IdTinh");
            DropColumn("dbo.Portal_DXGiaMayThiCong", "ThangQuy");
            DropColumn("dbo.Portal_DXGiaMayThiCong", "Nam");
            DropColumn("dbo.Portal_DXGiaMayThiCong", "IdTinh");
        }
    }
}
