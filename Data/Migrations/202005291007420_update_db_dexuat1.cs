namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_db_dexuat1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DeXuatChiSoGia", "IdTrangThaiDinhMuc", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DeXuatDonGia", "IdTrangThaiDinhMuc", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DeXuatCaMayVaTBTC", "IdTrangThaiDinhMuc", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdTrangThaiDinhMuc", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DeXuatGIaNhanCong", "IdTrangThaiDinhMuc", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DeXuatSuatVonDauTu", "IdTrangThaiDinhMuc", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DeXuatGiaVatLieu", "IdTrangThaiDinhMuc", c => c.Int(nullable: false));
            CreateIndex("dbo.Portal_DeXuatChiSoGia", "IdTrangThaiDinhMuc");
            CreateIndex("dbo.Portal_DeXuatDonGia", "IdTrangThaiDinhMuc");
            CreateIndex("dbo.Portal_DeXuatCaMayVaTBTC", "IdTrangThaiDinhMuc");
            CreateIndex("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdTrangThaiDinhMuc");
            CreateIndex("dbo.Portal_DeXuatGIaNhanCong", "IdTrangThaiDinhMuc");
            CreateIndex("dbo.Portal_DeXuatSuatVonDauTu", "IdTrangThaiDinhMuc");
            CreateIndex("dbo.Portal_DeXuatGiaVatLieu", "IdTrangThaiDinhMuc");
            AddForeignKey("dbo.Portal_DeXuatChiSoGia", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_DeXuatDonGia", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_DeXuatCaMayVaTBTC", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_DeXuatGIaNhanCong", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_DeXuatSuatVonDauTu", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Portal_DeXuatGiaVatLieu", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DeXuatGiaVatLieu", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatSuatVonDauTu", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatGIaNhanCong", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatCaMayVaTBTC", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatDonGia", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatChiSoGia", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropIndex("dbo.Portal_DeXuatGiaVatLieu", new[] { "IdTrangThaiDinhMuc" });
            DropIndex("dbo.Portal_DeXuatSuatVonDauTu", new[] { "IdTrangThaiDinhMuc" });
            DropIndex("dbo.Portal_DeXuatGIaNhanCong", new[] { "IdTrangThaiDinhMuc" });
            DropIndex("dbo.Portal_DeXuatQuanLyHopDongXayDung", new[] { "IdTrangThaiDinhMuc" });
            DropIndex("dbo.Portal_DeXuatCaMayVaTBTC", new[] { "IdTrangThaiDinhMuc" });
            DropIndex("dbo.Portal_DeXuatDonGia", new[] { "IdTrangThaiDinhMuc" });
            DropIndex("dbo.Portal_DeXuatChiSoGia", new[] { "IdTrangThaiDinhMuc" });
            DropColumn("dbo.Portal_DeXuatGiaVatLieu", "IdTrangThaiDinhMuc");
            DropColumn("dbo.Portal_DeXuatSuatVonDauTu", "IdTrangThaiDinhMuc");
            DropColumn("dbo.Portal_DeXuatGIaNhanCong", "IdTrangThaiDinhMuc");
            DropColumn("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdTrangThaiDinhMuc");
            DropColumn("dbo.Portal_DeXuatCaMayVaTBTC", "IdTrangThaiDinhMuc");
            DropColumn("dbo.Portal_DeXuatDonGia", "IdTrangThaiDinhMuc");
            DropColumn("dbo.Portal_DeXuatChiSoGia", "IdTrangThaiDinhMuc");
        }
    }
}
