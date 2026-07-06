namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDienDan270904 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanNhomChuDes", "SoThuTu", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanNhomChuDes", "SoThuTu");
        }
    }
}
