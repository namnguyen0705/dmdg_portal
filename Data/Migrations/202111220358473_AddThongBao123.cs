namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddThongBao123 : DbMigration
    {
        public override void Up()
        {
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
            
            CreateTable(
                "dbo.ThongBaoUsers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(),
                        HasRead = c.Boolean(nullable: false),
                        ThongBaoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ThongBaos", t => t.ThongBaoId, cascadeDelete: true)
                .Index(t => t.ThongBaoId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ThongBaoUsers", "ThongBaoId", "dbo.ThongBaos");
            DropIndex("dbo.ThongBaoUsers", new[] { "ThongBaoId" });
            DropTable("dbo.ThongBaoUsers");
            DropTable("dbo.ThongBaos");
        }
    }
}
