namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTablePortalPost131101 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.PortalPosts", "Name", c => c.String(nullable: false));
            AlterColumn("dbo.PortalPosts", "Alias", c => c.String(nullable: false, maxLength: 8000, unicode: false));
            AlterColumn("dbo.PortalPosts", "Image", c => c.String());
            AlterColumn("dbo.PortalPosts", "Description", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.PortalPosts", "Description", c => c.String(maxLength: 500));
            AlterColumn("dbo.PortalPosts", "Image", c => c.String(maxLength: 256));
            AlterColumn("dbo.PortalPosts", "Alias", c => c.String(nullable: false, maxLength: 256, unicode: false));
            AlterColumn("dbo.PortalPosts", "Name", c => c.String(nullable: false, maxLength: 256));
        }
    }
}
