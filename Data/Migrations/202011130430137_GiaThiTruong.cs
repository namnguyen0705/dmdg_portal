namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GiaThiTruong : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalGTTCategories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 256),
                        Alias = c.String(nullable: false, maxLength: 256, unicode: false),
                        Description = c.String(maxLength: 500),
                        ParentId = c.Int(),
                        DisplayOrder = c.Int(),
                        Image = c.String(maxLength: 256),
                        IconCss = c.String(maxLength: 256),
                        HomeFlag = c.Boolean(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalPostCategories", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.PortalGTTs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Alias = c.String(nullable: false, maxLength: 8000, unicode: false),
                        CategoryId = c.Int(nullable: false),
                        Image = c.String(),
                        Description = c.String(),
                        Content = c.String(),
                        HomeFlag = c.Boolean(),
                        HotFlag = c.Boolean(),
                        ViewCount = c.Int(),
                        HienThi = c.Int(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalGTTCategories", t => t.CategoryId, cascadeDelete: true)
                .Index(t => t.CategoryId);
            
            CreateTable(
                "dbo.PortalGTTTiepNhans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Email = c.String(),
                        Phone = c.String(),
                        Content = c.String(),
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
            
            AddColumn("dbo.PortalPosts", "PortalGTTCategory_Id", c => c.Int());
            CreateIndex("dbo.PortalPosts", "PortalGTTCategory_Id");
            AddForeignKey("dbo.PortalPosts", "PortalGTTCategory_Id", "dbo.PortalGTTCategories", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalGTTs", "CategoryId", "dbo.PortalGTTCategories");
            DropForeignKey("dbo.PortalPosts", "PortalGTTCategory_Id", "dbo.PortalGTTCategories");
            DropForeignKey("dbo.PortalGTTCategories", "ParentId", "dbo.PortalPostCategories");
            DropIndex("dbo.PortalGTTs", new[] { "CategoryId" });
            DropIndex("dbo.PortalGTTCategories", new[] { "ParentId" });
            DropIndex("dbo.PortalPosts", new[] { "PortalGTTCategory_Id" });
            DropColumn("dbo.PortalPosts", "PortalGTTCategory_Id");
            DropTable("dbo.PortalGTTTiepNhans");
            DropTable("dbo.PortalGTTs");
            DropTable("dbo.PortalGTTCategories");
        }
    }
}
