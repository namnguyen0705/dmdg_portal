namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableCoQuanBanHanh091201 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalCoQuanBanHanhs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenCoQuan = c.String(nullable: false, maxLength: 256),
                        DiaChi = c.String(maxLength: 256),
                        DienThoai = c.String(maxLength: 256),
                        Email = c.String(maxLength: 256),
                        GhiChu = c.String(maxLength: 256),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.PortalDocuments", "IdCoQuanBanHanh", c => c.Int());
            AddColumn("dbo.PortalDocuments", "IdThayTheVanBan", c => c.Int());
            AddColumn("dbo.PortalDocuments", "TinhTrang", c => c.Int(nullable: false));
            CreateIndex("dbo.PortalDocuments", "IdCoQuanBanHanh");
            CreateIndex("dbo.PortalDocuments", "IdThayTheVanBan");
            AddForeignKey("dbo.PortalDocuments", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
            AddForeignKey("dbo.PortalDocuments", "IdThayTheVanBan", "dbo.PortalDocuments", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalDocuments", "IdThayTheVanBan", "dbo.PortalDocuments");
            DropForeignKey("dbo.PortalDocuments", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropIndex("dbo.PortalDocuments", new[] { "IdThayTheVanBan" });
            DropIndex("dbo.PortalDocuments", new[] { "IdCoQuanBanHanh" });
            DropColumn("dbo.PortalDocuments", "TinhTrang");
            DropColumn("dbo.PortalDocuments", "IdThayTheVanBan");
            DropColumn("dbo.PortalDocuments", "IdCoQuanBanHanh");
            DropTable("dbo.PortalCoQuanBanHanhs");
        }
    }
}
