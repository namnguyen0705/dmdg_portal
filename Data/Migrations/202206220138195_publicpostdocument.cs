namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class publicpostdocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalPosts", "PublicDate", c => c.DateTime());
            AddColumn("dbo.PortalPosts", "PublicBy", c => c.String(maxLength: 256));
            AddColumn("dbo.PortalDocuments", "PublicDate", c => c.DateTime());
            AddColumn("dbo.PortalDocuments", "PublicBy", c => c.String(maxLength: 256));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalDocuments", "PublicBy");
            DropColumn("dbo.PortalDocuments", "PublicDate");
            DropColumn("dbo.PortalPosts", "PublicBy");
            DropColumn("dbo.PortalPosts", "PublicDate");
        }
    }
}
