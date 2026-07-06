namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTablePortalLibrary121102 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalLibraries", "Alias", c => c.String(nullable: false, maxLength: 256, unicode: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalLibraries", "Alias");
        }
    }
}
