namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditCSGDX1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "NamCongBo", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "NamCongBo", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "NamCongBo", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "NamCongBo", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "NamCongBo", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "NamCongBo", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "NamCongBo", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "NamCongBo", c => c.Int(nullable: false));
        }
    }
}
