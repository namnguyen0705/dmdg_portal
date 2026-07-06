namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditLinkWeb : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalLinkWebs", "ThoiGianDang", c => c.DateTime());
            AddColumn("dbo.PortalLinkWebs", "ThoiGianHetHan", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalLinkWebs", "ThoiGianHetHan");
            DropColumn("dbo.PortalLinkWebs", "ThoiGianDang");
        }
    }
}
