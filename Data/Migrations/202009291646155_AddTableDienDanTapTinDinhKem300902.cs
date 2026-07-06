namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableDienDanTapTinDinhKem300902 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DienDanTapTinDinhKems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdBaiViet = c.Int(),
                        IdBinhLuan = c.Int(),
                        TenTapTin = c.String(),
                        Size = c.Double(nullable: false),
                        DuongDan = c.String(),
                        View = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DienDanBaiViets", t => t.IdBaiViet)
                .ForeignKey("dbo.DienDanBinhLuans", t => t.IdBinhLuan)
                .Index(t => t.IdBaiViet)
                .Index(t => t.IdBinhLuan);
            
            DropColumn("dbo.DienDanBaiViets", "TapTinDinhKem");
            DropColumn("dbo.DienDanBinhLuans", "TapTinDinhKem");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DienDanBinhLuans", "TapTinDinhKem", c => c.String());
            AddColumn("dbo.DienDanBaiViets", "TapTinDinhKem", c => c.String());
            DropForeignKey("dbo.DienDanTapTinDinhKems", "IdBinhLuan", "dbo.DienDanBinhLuans");
            DropForeignKey("dbo.DienDanTapTinDinhKems", "IdBaiViet", "dbo.DienDanBaiViets");
            DropIndex("dbo.DienDanTapTinDinhKems", new[] { "IdBinhLuan" });
            DropIndex("dbo.DienDanTapTinDinhKems", new[] { "IdBaiViet" });
            DropTable("dbo.DienDanTapTinDinhKems");
        }
    }
}
