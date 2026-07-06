namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDienDan270903 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanChuDes", "SoThuTu", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanChuDes", "SoThuTu");
        }
    }
}
