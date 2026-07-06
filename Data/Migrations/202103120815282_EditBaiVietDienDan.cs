namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditBaiVietDienDan : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanBaiViets", "PheDuyet", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanBaiViets", "PheDuyet");
        }
    }
}
