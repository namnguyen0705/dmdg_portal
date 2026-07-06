namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTiepNhanGia1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTTiepNhans", "TrangThai", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTTiepNhans", "TrangThai");
        }
    }
}
