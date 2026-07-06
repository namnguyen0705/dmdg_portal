namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateportalfeedback : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalFeedbacks", "isView", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalFeedbacks", "isView");
        }
    }
}
