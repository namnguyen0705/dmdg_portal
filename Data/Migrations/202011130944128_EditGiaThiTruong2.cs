namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditGiaThiTruong2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTs", "SoHieu", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTs", "SoHieu");
        }
    }
}
