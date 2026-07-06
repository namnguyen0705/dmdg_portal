namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableLinkWeb011101 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalLinkWebs", "DisplayOrder", c => c.Int());
            AddColumn("dbo.PortalLinkWebs", "Description", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalLinkWebs", "Description");
            DropColumn("dbo.PortalLinkWebs", "DisplayOrder");
        }
    }
}
