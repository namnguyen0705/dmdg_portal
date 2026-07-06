namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class portalGttTiepNhanModel_update : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTTiepNhans", "DiaDiemBaoGia", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTTiepNhans", "DiaDiemBaoGia");
        }
    }
}
