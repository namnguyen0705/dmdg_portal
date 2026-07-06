namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableYeuCauThayDoi011001 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.YeuCauThayDoiPhanMems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdYeuCau = c.Int(nullable: false),
                        IdPhanMem = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PhanMems", t => t.IdPhanMem, cascadeDelete: true)
                .ForeignKey("dbo.YeuCauThayDois", t => t.IdYeuCau, cascadeDelete: true)
                .Index(t => t.IdYeuCau)
                .Index(t => t.IdPhanMem);
            
            CreateTable(
                "dbo.YeuCauThayDois",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdUser = c.String(maxLength: 128),
                        NoiDung = c.String(),
                        Ten = c.String(),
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
                .ForeignKey("dbo.AppUsers", t => t.IdUser)
                .Index(t => t.IdUser);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.YeuCauThayDoiPhanMems", "IdYeuCau", "dbo.YeuCauThayDois");
            DropForeignKey("dbo.YeuCauThayDois", "IdUser", "dbo.AppUsers");
            DropForeignKey("dbo.YeuCauThayDoiPhanMems", "IdPhanMem", "dbo.PhanMems");
            DropIndex("dbo.YeuCauThayDois", new[] { "IdUser" });
            DropIndex("dbo.YeuCauThayDoiPhanMems", new[] { "IdPhanMem" });
            DropIndex("dbo.YeuCauThayDoiPhanMems", new[] { "IdYeuCau" });
            DropTable("dbo.YeuCauThayDois");
            DropTable("dbo.YeuCauThayDoiPhanMems");
        }
    }
}
