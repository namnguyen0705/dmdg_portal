namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDienDanBaiViet290901 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanBaiViets", "IdTaiKhoanTao", c => c.String(maxLength: 128));
            AddColumn("dbo.DienDanBinhLuans", "IdTaiKhoanTao", c => c.String(maxLength: 128));
            CreateIndex("dbo.DienDanBaiViets", "IdTaiKhoanTao");
            CreateIndex("dbo.DienDanBinhLuans", "IdTaiKhoanTao");
            AddForeignKey("dbo.DienDanBaiViets", "IdTaiKhoanTao", "dbo.AppUsers", "Id");
            AddForeignKey("dbo.DienDanBinhLuans", "IdTaiKhoanTao", "dbo.AppUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DienDanBinhLuans", "IdTaiKhoanTao", "dbo.AppUsers");
            DropForeignKey("dbo.DienDanBaiViets", "IdTaiKhoanTao", "dbo.AppUsers");
            DropIndex("dbo.DienDanBinhLuans", new[] { "IdTaiKhoanTao" });
            DropIndex("dbo.DienDanBaiViets", new[] { "IdTaiKhoanTao" });
            DropColumn("dbo.DienDanBinhLuans", "IdTaiKhoanTao");
            DropColumn("dbo.DienDanBaiViets", "IdTaiKhoanTao");
        }
    }
}
