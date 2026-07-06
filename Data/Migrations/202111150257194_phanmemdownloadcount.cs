namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class phanmemdownloadcount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalPagePhanmems", "DownloadCount", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalPagePhanmems", "DownloadCount");
        }
    }
}
