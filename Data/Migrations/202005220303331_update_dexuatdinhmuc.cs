namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_dexuatdinhmuc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "ParentId", c => c.Int());
            CreateIndex("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "ParentId");
            AddForeignKey("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "ParentId", "dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "ParentId", "dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep");
            DropIndex("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", new[] { "ParentId" });
            DropColumn("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "ParentId");
        }
    }
}
