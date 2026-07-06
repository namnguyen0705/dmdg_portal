namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDienDanBinhLuan300901 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanBinhLuans", "TapTinDinhKem", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanBinhLuans", "TapTinDinhKem");
        }
    }
}
