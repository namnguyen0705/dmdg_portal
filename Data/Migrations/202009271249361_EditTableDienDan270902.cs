namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDienDan270902 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanBaiViets", "TenTaiKhoanTao", c => c.String());
            AddColumn("dbo.DienDanBinhLuans", "TenTaiKhoanTao", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanBinhLuans", "TenTaiKhoanTao");
            DropColumn("dbo.DienDanBaiViets", "TenTaiKhoanTao");
        }
    }
}
