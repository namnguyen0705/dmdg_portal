namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableLibrary011102 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalLibraries", "ThumbnailImage", c => c.String(maxLength: 256));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalLibraries", "ThumbnailImage");
        }
    }
}
