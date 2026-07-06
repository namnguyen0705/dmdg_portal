namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NewRelationCoQuanLoaiVB : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalCoQuanBanHanhDocumentCategory",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        IDCoQuanBanHanh = c.Int(nullable: false),
                        IDPortalDocumentCategory = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IDCoQuanBanHanh, cascadeDelete: true)
                .ForeignKey("dbo.PortalDocumentCategories", t => t.IDPortalDocumentCategory, cascadeDelete: true)
                .Index(t => t.IDCoQuanBanHanh)
                .Index(t => t.IDPortalDocumentCategory);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalCoQuanBanHanhDocumentCategory", "IDPortalDocumentCategory", "dbo.PortalDocumentCategories");
            DropForeignKey("dbo.PortalCoQuanBanHanhDocumentCategory", "IDCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropIndex("dbo.PortalCoQuanBanHanhDocumentCategory", new[] { "IDPortalDocumentCategory" });
            DropIndex("dbo.PortalCoQuanBanHanhDocumentCategory", new[] { "IDCoQuanBanHanh" });
            DropTable("dbo.PortalCoQuanBanHanhDocumentCategory");
        }
    }
}
