namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDienDan300901 : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.DienDanBinhLuans", "IdBaiViet");
            AddForeignKey("dbo.DienDanBinhLuans", "IdBaiViet", "dbo.DienDanBaiViets", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DienDanBinhLuans", "IdBaiViet", "dbo.DienDanBaiViets");
            DropIndex("dbo.DienDanBinhLuans", new[] { "IdBaiViet" });
        }
    }
}
