namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addtochuccannhanportaldocument : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ThongBaoUsers", "ThongBaoId", "dbo.ThongBaos");
            DropIndex("dbo.ThongBaoUsers", new[] { "ThongBaoId" });
            AddColumn("dbo.PortalDocuments", "ToChucCaNhan", c => c.String());
            DropTable("dbo.ThongBaos");
            DropTable("dbo.ThongBaoUsers");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.ThongBaoUsers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(),
                        HasRead = c.Boolean(nullable: false),
                        ThongBaoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ThongBaos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        Content = c.String(),
                        Link = c.String(),
                        CreatedDate = c.DateTime(nullable: false),
                        CreatedBy = c.String(),
                        Status = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            DropColumn("dbo.PortalDocuments", "ToChucCaNhan");
            CreateIndex("dbo.ThongBaoUsers", "ThongBaoId");
            AddForeignKey("dbo.ThongBaoUsers", "ThongBaoId", "dbo.ThongBaos", "Id", cascadeDelete: true);
        }
    }
}
