namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTiepNhanGiaTT : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTNhoms", "IDGTTTiepNhan", c => c.Int());
            AddColumn("dbo.PortalGTTTiepNhans", "TenDoanhNghiep", c => c.String());
            AddColumn("dbo.PortalGTTTiepNhans", "ThoiDiemBaoGia", c => c.DateTime());
            AddColumn("dbo.PortalGTTTiepNhans", "ThoiHanBaoGia", c => c.DateTime());
            CreateIndex("dbo.PortalGTTNhoms", "IDGTTTiepNhan");
            AddForeignKey("dbo.PortalGTTNhoms", "IDGTTTiepNhan", "dbo.PortalGTTTiepNhans", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalGTTNhoms", "IDGTTTiepNhan", "dbo.PortalGTTTiepNhans");
            DropIndex("dbo.PortalGTTNhoms", new[] { "IDGTTTiepNhan" });
            DropColumn("dbo.PortalGTTTiepNhans", "ThoiHanBaoGia");
            DropColumn("dbo.PortalGTTTiepNhans", "ThoiDiemBaoGia");
            DropColumn("dbo.PortalGTTTiepNhans", "TenDoanhNghiep");
            DropColumn("dbo.PortalGTTNhoms", "IDGTTTiepNhan");
        }
    }
}
