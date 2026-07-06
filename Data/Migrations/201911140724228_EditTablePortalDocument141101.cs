namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTablePortalDocument141101 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.PortalDocuments", "Name", c => c.String(nullable: false));
            AlterColumn("dbo.PortalDocuments", "Alias", c => c.String(nullable: false, maxLength: 8000, unicode: false));
            AlterColumn("dbo.PortalDocuments", "FilePath", c => c.String());
            AlterColumn("dbo.PortalDocuments", "Description", c => c.String());
            AlterColumn("dbo.PortalDocuments", "Source", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.PortalDocuments", "Source", c => c.String(maxLength: 256));
            AlterColumn("dbo.PortalDocuments", "Description", c => c.String(maxLength: 500));
            AlterColumn("dbo.PortalDocuments", "FilePath", c => c.String(maxLength: 256));
            AlterColumn("dbo.PortalDocuments", "Alias", c => c.String(nullable: false, maxLength: 256, unicode: false));
            AlterColumn("dbo.PortalDocuments", "Name", c => c.String(nullable: false, maxLength: 256));
        }
    }
}
