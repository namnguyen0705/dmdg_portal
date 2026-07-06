namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditContactDetail : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "Favicon", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalContactDetails", "Favicon");
        }
    }
}
