namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditCoQuanBanHanh : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalCoQuanBanHanhs", "DisplayOrder", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalCoQuanBanHanhs", "DisplayOrder");
        }
    }
}
