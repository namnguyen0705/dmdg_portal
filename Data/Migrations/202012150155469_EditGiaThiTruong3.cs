namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditGiaThiTruong3 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.PortalGTTs", "CategoryId", "dbo.PortalGTTCategories");
            DropIndex("dbo.PortalGTTs", new[] { "CategoryId" });
            CreateTable(
                "dbo.PortalGTTNhoms",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDGTT = c.Int(),
                        CategoryId = c.Int(),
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
                .ForeignKey("dbo.PortalGTTs", t => t.IDGTT)
                .ForeignKey("dbo.PortalGTTCategories", t => t.CategoryId)
                .Index(t => t.IDGTT)
                .Index(t => t.CategoryId);
            
            DropColumn("dbo.PortalGTTs", "CategoryId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.PortalGTTs", "CategoryId", c => c.Int(nullable: false));
            DropForeignKey("dbo.PortalGTTNhoms", "CategoryId", "dbo.PortalGTTCategories");
            DropForeignKey("dbo.PortalGTTNhoms", "IDGTT", "dbo.PortalGTTs");
            DropIndex("dbo.PortalGTTNhoms", new[] { "CategoryId" });
            DropIndex("dbo.PortalGTTNhoms", new[] { "IDGTT" });
            DropTable("dbo.PortalGTTNhoms");
            CreateIndex("dbo.PortalGTTs", "CategoryId");
            AddForeignKey("dbo.PortalGTTs", "CategoryId", "dbo.PortalGTTCategories", "Id", cascadeDelete: true);
        }
    }
}
