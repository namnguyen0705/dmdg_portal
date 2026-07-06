namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeXuatCoQuanBanHanh : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_DeXuatCaMayVaTBTC", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatChiSoGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatGIaNhanCong", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatSuatVonDauTu", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatGiaVatLieu", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropIndex("dbo.Portal_DeXuatCaMayVaTBTC", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_DeXuatChiSoGia", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_DeXuatDonGia", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_DeXuatGIaNhanCong", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_DeXuatQuanLyHopDongXayDung", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_DeXuatSuatVonDauTu", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_DeXuatGiaVatLieu", new[] { "IdCoQuanBanHanh" });
        }
        
        public override void Down()
        {
            CreateIndex("dbo.Portal_DeXuatGiaVatLieu", "IdCoQuanBanHanh");
            CreateIndex("dbo.Portal_DeXuatSuatVonDauTu", "IdCoQuanBanHanh");
            CreateIndex("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdCoQuanBanHanh");
            CreateIndex("dbo.Portal_DeXuatGIaNhanCong", "IdCoQuanBanHanh");
            CreateIndex("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh");
            CreateIndex("dbo.Portal_DeXuatChiSoGia", "IdCoQuanBanHanh");
            CreateIndex("dbo.Portal_DeXuatCaMayVaTBTC", "IdCoQuanBanHanh");
            AddForeignKey("dbo.Portal_DeXuatGiaVatLieu", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
            AddForeignKey("dbo.Portal_DeXuatSuatVonDauTu", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
            AddForeignKey("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
            AddForeignKey("dbo.Portal_DeXuatGIaNhanCong", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
            AddForeignKey("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
            AddForeignKey("dbo.Portal_DeXuatChiSoGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
            AddForeignKey("dbo.Portal_DeXuatCaMayVaTBTC", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
        }
    }
}
