namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditCSGDX : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DXChiSoGia", "CoQuanCongBo", c => c.String());
            AddColumn("dbo.Portal_DXChiSoGia", "NamGoc", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DXChiSoGia", "NamGoc");
            DropColumn("dbo.Portal_DXChiSoGia", "CoQuanCongBo");
        }
    }
}
