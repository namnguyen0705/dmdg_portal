namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatevipham : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanBaiViets", "isViPham", c => c.Boolean());
            AddColumn("dbo.DienDanBinhLuans", "isViPham", c => c.Boolean());
            AddColumn("dbo.PortalComments", "isViPham", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalComments", "isViPham");
            DropColumn("dbo.DienDanBinhLuans", "isViPham");
            DropColumn("dbo.DienDanBaiViets", "isViPham");
        }
    }
}
