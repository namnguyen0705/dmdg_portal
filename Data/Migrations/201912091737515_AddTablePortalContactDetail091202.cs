namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTablePortalContactDetail091202 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "TenTiengAnh", c => c.String());
            AddColumn("dbo.PortalContactDetails", "Fax", c => c.String(maxLength: 128));
            DropColumn("dbo.PortalContactDetails", "HotLine");
        }
        
        public override void Down()
        {
            AddColumn("dbo.PortalContactDetails", "HotLine", c => c.String(maxLength: 128));
            DropColumn("dbo.PortalContactDetails", "Fax");
            DropColumn("dbo.PortalContactDetails", "TenTiengAnh");
        }
    }
}
