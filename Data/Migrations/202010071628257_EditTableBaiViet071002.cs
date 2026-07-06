namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableBaiViet071002 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanBaiViets", "SoLike", c => c.Int(nullable: false));
            AddColumn("dbo.DienDanBinhLuans", "SoLike", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanBinhLuans", "SoLike");
            DropColumn("dbo.DienDanBaiViets", "SoLike");
        }
    }
}
