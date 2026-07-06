namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditGiaTTTiepNhan : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.PortalGTTTiepNhans", "TenDoanhNghiep");
            DropColumn("dbo.PortalGTTTiepNhans", "Email");
            DropColumn("dbo.PortalGTTTiepNhans", "Phone");
            DropColumn("dbo.PortalGTTTiepNhans", "Image");
        }
        
        public override void Down()
        {
            AddColumn("dbo.PortalGTTTiepNhans", "Image", c => c.String());
            AddColumn("dbo.PortalGTTTiepNhans", "Phone", c => c.String());
            AddColumn("dbo.PortalGTTTiepNhans", "Email", c => c.String());
            AddColumn("dbo.PortalGTTTiepNhans", "TenDoanhNghiep", c => c.String());
        }
    }
}
