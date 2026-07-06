namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableFeedback111201 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalFeedbacks", "MucDongGop", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalFeedbacks", "MucDongGop");
        }
    }
}
