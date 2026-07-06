namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDienDan270905 : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.DienDanBaiViets", "IdChuDe");
            CreateIndex("dbo.DienDanChuDes", "IdNhomChuDe");
            AddForeignKey("dbo.DienDanChuDes", "IdNhomChuDe", "dbo.DienDanNhomChuDes", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DienDanBaiViets", "IdChuDe", "dbo.DienDanChuDes", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DienDanBaiViets", "IdChuDe", "dbo.DienDanChuDes");
            DropForeignKey("dbo.DienDanChuDes", "IdNhomChuDe", "dbo.DienDanNhomChuDes");
            DropIndex("dbo.DienDanChuDes", new[] { "IdNhomChuDe" });
            DropIndex("dbo.DienDanBaiViets", new[] { "IdChuDe" });
        }
    }
}
