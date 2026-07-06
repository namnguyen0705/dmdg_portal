namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableHuongDan151201 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalDanhMucHuongDans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ParentId = c.Int(),
                        Ten = c.String(maxLength: 256),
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalDanhMucHuongDans", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.PortalHuongDans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdDanhMuc = c.Int(),
                        TenHuongDan = c.String(maxLength: 256),
                        NoiDung = c.String(),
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
                .ForeignKey("dbo.PortalDanhMucHuongDans", t => t.IdDanhMuc)
                .Index(t => t.IdDanhMuc);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalHuongDans", "IdDanhMuc", "dbo.PortalDanhMucHuongDans");
            DropForeignKey("dbo.PortalDanhMucHuongDans", "ParentId", "dbo.PortalDanhMucHuongDans");
            DropIndex("dbo.PortalHuongDans", new[] { "IdDanhMuc" });
            DropIndex("dbo.PortalDanhMucHuongDans", new[] { "ParentId" });
            DropTable("dbo.PortalHuongDans");
            DropTable("dbo.PortalDanhMucHuongDans");
        }
    }
}
