namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FileMauDangKy : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "FileMauDangKyUrl", c => c.String());
            AddColumn("dbo.PortalContactDetails", "TenFileMau", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalContactDetails", "TenFileMau");
            DropColumn("dbo.PortalContactDetails", "FileMauDangKyUrl");
        }
    }
}
