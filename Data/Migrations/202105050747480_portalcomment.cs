namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class portalcomment : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.PortalComments", "FullName", c => c.String(nullable: false, maxLength: 128));
            AlterColumn("dbo.PortalComments", "Content", c => c.String(nullable: false));
            AlterColumn("dbo.PortalComments", "Email", c => c.String(nullable: false, maxLength: 128));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.PortalComments", "Email", c => c.String(maxLength: 128));
            AlterColumn("dbo.PortalComments", "Content", c => c.String());
            AlterColumn("dbo.PortalComments", "FullName", c => c.String(maxLength: 128));
        }
    }
}
