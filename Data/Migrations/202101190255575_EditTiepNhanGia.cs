namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTiepNhanGia : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTTiepNhans", "Image", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTTiepNhans", "Image");
        }
    }
}
