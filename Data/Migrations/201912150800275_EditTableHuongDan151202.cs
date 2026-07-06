namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableHuongDan151202 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalDanhMucHuongDans", "DisplayOrder", c => c.Int());
            AddColumn("dbo.PortalHuongDans", "DisplayOrder", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalHuongDans", "DisplayOrder");
            DropColumn("dbo.PortalDanhMucHuongDans", "DisplayOrder");
        }
    }
}
