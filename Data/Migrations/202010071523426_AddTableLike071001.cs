namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableLike071001 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Likes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdBaiViet = c.Int(),
                        IdBinhLuan = c.Int(),
                        IdUser = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AppUsers", t => t.IdUser)
                .ForeignKey("dbo.DienDanBaiViets", t => t.IdBaiViet)
                .ForeignKey("dbo.DienDanBinhLuans", t => t.IdBinhLuan)
                .Index(t => t.IdBaiViet)
                .Index(t => t.IdBinhLuan)
                .Index(t => t.IdUser);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Likes", "IdBinhLuan", "dbo.DienDanBinhLuans");
            DropForeignKey("dbo.Likes", "IdBaiViet", "dbo.DienDanBaiViets");
            DropForeignKey("dbo.Likes", "IdUser", "dbo.AppUsers");
            DropIndex("dbo.Likes", new[] { "IdUser" });
            DropIndex("dbo.Likes", new[] { "IdBinhLuan" });
            DropIndex("dbo.Likes", new[] { "IdBaiViet" });
            DropTable("dbo.Likes");
        }
    }
}
