namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTablePhanmem011001 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AppUserPhanMems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdUser = c.String(maxLength: 128),
                        IdPhanMem = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AppUsers", t => t.IdUser)
                .ForeignKey("dbo.PhanMems", t => t.IdPhanMem, cascadeDelete: true)
                .Index(t => t.IdUser)
                .Index(t => t.IdPhanMem);
            
            CreateTable(
                "dbo.PhanMems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ma = c.String(maxLength: 50),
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
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AppUserPhanMems", "IdPhanMem", "dbo.PhanMems");
            DropForeignKey("dbo.AppUserPhanMems", "IdUser", "dbo.AppUsers");
            DropIndex("dbo.AppUserPhanMems", new[] { "IdPhanMem" });
            DropIndex("dbo.AppUserPhanMems", new[] { "IdUser" });
            DropTable("dbo.PhanMems");
            DropTable("dbo.AppUserPhanMems");
        }
    }
}
