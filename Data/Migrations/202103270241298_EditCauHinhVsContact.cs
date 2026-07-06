namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditCauHinhVsContact : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "EmailTaiKhoanKhoa", c => c.String());
            AddColumn("dbo.PortalContacts", "isView", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalContacts", "isView");
            DropColumn("dbo.CauHinhSites", "EmailTaiKhoanKhoa");
        }
    }
}
