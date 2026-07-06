namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FileCaNhanContactDetail : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "FileMauDangKyCaNhanUrl", c => c.String());
            AddColumn("dbo.PortalContactDetails", "TenFileMauCaNhan", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalContactDetails", "TenFileMauCaNhan");
            DropColumn("dbo.PortalContactDetails", "FileMauDangKyCaNhanUrl");
        }
    }
}
