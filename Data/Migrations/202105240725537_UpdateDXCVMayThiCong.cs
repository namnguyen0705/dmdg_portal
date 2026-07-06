namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDXCVMayThiCong : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhomMayVaThietBiThiCong", c => c.String());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "SoCaNam", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuSoTieuHao", c => c.Double());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhanCongSoTieuHao", c => c.Double());
            AddColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NguyenGia", c => c.Double());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NguyenGia");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhanCongSoTieuHao");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuSoTieuHao");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "SoCaNam");
            DropColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhomMayVaThietBiThiCong");
        }
    }
}
