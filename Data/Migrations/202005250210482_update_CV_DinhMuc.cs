namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_CV_DinhMuc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_CongViecDinhMuc_DuToanXayDung", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_CongViecDinhMuc_NSLD", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_CongViecDinhMucVatLieu", "Order", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_CongViecDinhMucVatLieu", "Order");
            DropColumn("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", "Order");
            DropColumn("dbo.Portal_CongViecDinhMuc_NSLD", "Order");
            DropColumn("dbo.Portal_CongViecDinhMuc_DuToanXayDung", "Order");
            DropColumn("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "Order");
            DropColumn("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "Order");
        }
    }
}
