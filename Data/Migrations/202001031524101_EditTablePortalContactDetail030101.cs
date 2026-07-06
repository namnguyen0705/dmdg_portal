namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTablePortalContactDetail030101 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "Twitter", c => c.String(maxLength: 256));
            AddColumn("dbo.PortalContactDetails", "Linkedin", c => c.String(maxLength: 256));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalContactDetails", "Linkedin");
            DropColumn("dbo.PortalContactDetails", "Twitter");
        }
    }
}
