namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_de_xuat_fix_Self_referencing_loop1 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_CongViecChiSoGia", "IdDeXuat", "dbo.Portal_DeXuatChiSoGia");
            DropForeignKey("dbo.Portal_CongViecGiaCaMayVaTBTC", "IdDeXuat", "dbo.Portal_DeXuatCaMayVaTBTC");
            DropForeignKey("dbo.Portal_CongViecHopDongXayDung", "IdDeXuat", "dbo.Portal_DeXuatQuanLyHopDongXayDung");
            DropForeignKey("dbo.Portal_CongViecNhanCong", "IdDeXuat", "dbo.Portal_DeXuatGIaNhanCong");
            DropForeignKey("dbo.Portal_CongViecSuatVonDauTu", "IdDeXuat", "dbo.Portal_DeXuatSuatVonDauTu");
            DropForeignKey("dbo.Portal_CongViecVatLieu", "IdDeXuat", "dbo.Portal_DeXuatGiaVatLieu");
            DropIndex("dbo.Portal_CongViecChiSoGia", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_CongViecGiaCaMayVaTBTC", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_CongViecHopDongXayDung", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_CongViecNhanCong", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_CongViecSuatVonDauTu", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_CongViecVatLieu", new[] { "IdDeXuat" });
            AddColumn("dbo.Portal_CongViecChiSoGia", "Portal_DeXuatChiSoGia_Id", c => c.Int());
            AddColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Portal_DeXuatCaMayVaTBTC_Id", c => c.Int());
            AddColumn("dbo.Portal_CongViecHopDongXayDung", "Portal_DeXuatQuanLyHopDongXayDung_Id", c => c.Int());
            AddColumn("dbo.Portal_CongViecNhanCong", "Portal_DeXuatGIaNhanCong_Id", c => c.Int());
            AddColumn("dbo.Portal_CongViecSuatVonDauTu", "Portal_DeXuatSuatVonDauTu_Id", c => c.Int());
            AddColumn("dbo.Portal_CongViecVatLieu", "Portal_DeXuatGiaVatLieu_Id", c => c.Int());
            CreateIndex("dbo.Portal_CongViecChiSoGia", "Portal_DeXuatChiSoGia_Id");
            CreateIndex("dbo.Portal_CongViecGiaCaMayVaTBTC", "Portal_DeXuatCaMayVaTBTC_Id");
            CreateIndex("dbo.Portal_CongViecHopDongXayDung", "Portal_DeXuatQuanLyHopDongXayDung_Id");
            CreateIndex("dbo.Portal_CongViecNhanCong", "Portal_DeXuatGIaNhanCong_Id");
            CreateIndex("dbo.Portal_CongViecSuatVonDauTu", "Portal_DeXuatSuatVonDauTu_Id");
            CreateIndex("dbo.Portal_CongViecVatLieu", "Portal_DeXuatGiaVatLieu_Id");
            AddForeignKey("dbo.Portal_CongViecChiSoGia", "Portal_DeXuatChiSoGia_Id", "dbo.Portal_DeXuatChiSoGia", "Id");
            AddForeignKey("dbo.Portal_CongViecGiaCaMayVaTBTC", "Portal_DeXuatCaMayVaTBTC_Id", "dbo.Portal_DeXuatCaMayVaTBTC", "Id");
            AddForeignKey("dbo.Portal_CongViecHopDongXayDung", "Portal_DeXuatQuanLyHopDongXayDung_Id", "dbo.Portal_DeXuatQuanLyHopDongXayDung", "Id");
            AddForeignKey("dbo.Portal_CongViecNhanCong", "Portal_DeXuatGIaNhanCong_Id", "dbo.Portal_DeXuatGIaNhanCong", "Id");
            AddForeignKey("dbo.Portal_CongViecSuatVonDauTu", "Portal_DeXuatSuatVonDauTu_Id", "dbo.Portal_DeXuatSuatVonDauTu", "Id");
            AddForeignKey("dbo.Portal_CongViecVatLieu", "Portal_DeXuatGiaVatLieu_Id", "dbo.Portal_DeXuatGiaVatLieu", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_CongViecVatLieu", "Portal_DeXuatGiaVatLieu_Id", "dbo.Portal_DeXuatGiaVatLieu");
            DropForeignKey("dbo.Portal_CongViecSuatVonDauTu", "Portal_DeXuatSuatVonDauTu_Id", "dbo.Portal_DeXuatSuatVonDauTu");
            DropForeignKey("dbo.Portal_CongViecNhanCong", "Portal_DeXuatGIaNhanCong_Id", "dbo.Portal_DeXuatGIaNhanCong");
            DropForeignKey("dbo.Portal_CongViecHopDongXayDung", "Portal_DeXuatQuanLyHopDongXayDung_Id", "dbo.Portal_DeXuatQuanLyHopDongXayDung");
            DropForeignKey("dbo.Portal_CongViecGiaCaMayVaTBTC", "Portal_DeXuatCaMayVaTBTC_Id", "dbo.Portal_DeXuatCaMayVaTBTC");
            DropForeignKey("dbo.Portal_CongViecChiSoGia", "Portal_DeXuatChiSoGia_Id", "dbo.Portal_DeXuatChiSoGia");
            DropIndex("dbo.Portal_CongViecVatLieu", new[] { "Portal_DeXuatGiaVatLieu_Id" });
            DropIndex("dbo.Portal_CongViecSuatVonDauTu", new[] { "Portal_DeXuatSuatVonDauTu_Id" });
            DropIndex("dbo.Portal_CongViecNhanCong", new[] { "Portal_DeXuatGIaNhanCong_Id" });
            DropIndex("dbo.Portal_CongViecHopDongXayDung", new[] { "Portal_DeXuatQuanLyHopDongXayDung_Id" });
            DropIndex("dbo.Portal_CongViecGiaCaMayVaTBTC", new[] { "Portal_DeXuatCaMayVaTBTC_Id" });
            DropIndex("dbo.Portal_CongViecChiSoGia", new[] { "Portal_DeXuatChiSoGia_Id" });
            DropColumn("dbo.Portal_CongViecVatLieu", "Portal_DeXuatGiaVatLieu_Id");
            DropColumn("dbo.Portal_CongViecSuatVonDauTu", "Portal_DeXuatSuatVonDauTu_Id");
            DropColumn("dbo.Portal_CongViecNhanCong", "Portal_DeXuatGIaNhanCong_Id");
            DropColumn("dbo.Portal_CongViecHopDongXayDung", "Portal_DeXuatQuanLyHopDongXayDung_Id");
            DropColumn("dbo.Portal_CongViecGiaCaMayVaTBTC", "Portal_DeXuatCaMayVaTBTC_Id");
            DropColumn("dbo.Portal_CongViecChiSoGia", "Portal_DeXuatChiSoGia_Id");
            CreateIndex("dbo.Portal_CongViecVatLieu", "IdDeXuat");
            CreateIndex("dbo.Portal_CongViecSuatVonDauTu", "IdDeXuat");
            CreateIndex("dbo.Portal_CongViecNhanCong", "IdDeXuat");
            CreateIndex("dbo.Portal_CongViecHopDongXayDung", "IdDeXuat");
            CreateIndex("dbo.Portal_CongViecGiaCaMayVaTBTC", "IdDeXuat");
            CreateIndex("dbo.Portal_CongViecChiSoGia", "IdDeXuat");
            AddForeignKey("dbo.Portal_CongViecVatLieu", "IdDeXuat", "dbo.Portal_DeXuatGiaVatLieu", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_CongViecSuatVonDauTu", "IdDeXuat", "dbo.Portal_DeXuatSuatVonDauTu", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_CongViecNhanCong", "IdDeXuat", "dbo.Portal_DeXuatGIaNhanCong", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_CongViecHopDongXayDung", "IdDeXuat", "dbo.Portal_DeXuatQuanLyHopDongXayDung", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_CongViecGiaCaMayVaTBTC", "IdDeXuat", "dbo.Portal_DeXuatCaMayVaTBTC", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_CongViecChiSoGia", "IdDeXuat", "dbo.Portal_DeXuatChiSoGia", "Id", cascadeDelete: true);
        }
    }
}
