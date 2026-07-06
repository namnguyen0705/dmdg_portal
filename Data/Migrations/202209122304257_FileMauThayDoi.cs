namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FileMauThayDoi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "FileMauThayDoiUrl", c => c.String());
            AddColumn("dbo.PortalContactDetails", "TenFileMauThayDoi", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalContactDetails", "TenFileMauThayDoi");
            DropColumn("dbo.PortalContactDetails", "FileMauThayDoiUrl");
        }
    }
}
