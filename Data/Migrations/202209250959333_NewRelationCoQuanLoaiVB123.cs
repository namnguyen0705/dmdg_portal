namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NewRelationCoQuanLoaiVB123 : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.PortalCoQuanBanHanhDocumentCategory", newName: "PortalCoQuanLoai");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.PortalCoQuanLoai", newName: "PortalCoQuanBanHanhDocumentCategory");
        }
    }
}
