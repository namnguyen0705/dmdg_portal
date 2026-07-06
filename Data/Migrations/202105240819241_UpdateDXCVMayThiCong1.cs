namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDXCVMayThiCong1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong", c => c.String());
            AlterColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhanCongDkMay", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "NhanCongDkMay", c => c.Double());
            AlterColumn("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "TieuHaoNhienLieuNangLuong", c => c.Double());
        }
    }
}
