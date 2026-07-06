namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditGiaThiTruong : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTs", "FilePath", c => c.String());
            AddColumn("dbo.PortalGTTTiepNhans", "FilePath", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTTiepNhans", "FilePath");
            DropColumn("dbo.PortalGTTs", "FilePath");
        }
    }
}
