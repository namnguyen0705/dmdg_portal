namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChucNangWeb : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AppUserWebs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdUser = c.String(maxLength: 128),
                        IdChucNangWeb = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AppUsers", t => t.IdUser)
                .ForeignKey("dbo.ChucNangWebs", t => t.IdChucNangWeb, cascadeDelete: true)
                .Index(t => t.IdUser)
                .Index(t => t.IdChucNangWeb);
            
            CreateTable(
                "dbo.ChucNangWebs",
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
            DropForeignKey("dbo.AppUserWebs", "IdChucNangWeb", "dbo.ChucNangWebs");
            DropForeignKey("dbo.AppUserWebs", "IdUser", "dbo.AppUsers");
            DropIndex("dbo.AppUserWebs", new[] { "IdChucNangWeb" });
            DropIndex("dbo.AppUserWebs", new[] { "IdUser" });
            DropTable("dbo.ChucNangWebs");
            DropTable("dbo.AppUserWebs");
        }
    }
}
