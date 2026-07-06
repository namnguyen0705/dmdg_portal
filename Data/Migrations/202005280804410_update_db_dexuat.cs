namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_db_dexuat : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropIndex("dbo.Portal_DeXuatDonGia", new[] { "IdCoQuanBanHanh" });
            RenameColumn(table: "dbo.Portal_CongViecDonGia", name: "IdDeXuatDonGia", newName: "IdDeXuat");
            RenameIndex(table: "dbo.Portal_CongViecDonGia", name: "IX_IdDeXuatDonGia", newName: "IX_IdDeXuat");
            CreateTable(
                "dbo.Portal_CongViecChiSoGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaHieu = c.String(),
                        LoaiCongTrinh = c.String(),
                        ChiSoGiaSoVoiNamGoc = c.Double(nullable: false),
                        ChiSoGiaSoVoiCungKyNamTruoc = c.Double(nullable: false),
                        ChiSoGiaSoVoiQuyTruoc = c.Double(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        IdDeXuat = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DeXuatChiSoGia", t => t.IdDeXuat, cascadeDelete: true)
                .Index(t => t.IdDeXuat);
            
            CreateTable(
                "dbo.Portal_DeXuatChiSoGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenChiSoGia = c.String(nullable: false, maxLength: 256),
                        IdCoQuanBanHanh = c.Int(),
                        NgayThangVanBan = c.DateTime(),
                        SoHieuVanBan = c.String(maxLength: 256),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecGiaCaMayVaTBTC",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaHieu = c.String(),
                        Vung = c.String(),
                        KhuVuc = c.String(),
                        Huyen = c.String(),
                        Nhom = c.String(),
                        LoaiCongViec = c.String(),
                        CapBac = c.String(),
                        TrinhDo = c.String(),
                        DieuKienLamViec = c.String(),
                        DonVi = c.String(),
                        DonGia = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        IdDeXuat = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DeXuatCaMayVaTBTC", t => t.IdDeXuat, cascadeDelete: true)
                .Index(t => t.IdDeXuat);
            
            CreateTable(
                "dbo.Portal_DeXuatCaMayVaTBTC",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenBangGia = c.String(nullable: false, maxLength: 256),
                        IdCoQuanBanHanh = c.Int(),
                        NgayThangVanBan = c.DateTime(),
                        SoHieuVanBan = c.String(maxLength: 256),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecHopDongXayDung",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GoiThau = c.String(),
                        DuAn = c.String(),
                        DiaDiem = c.String(),
                        TongMucDauTu = c.Double(nullable: false),
                        GiaGoiThau = c.Double(nullable: false),
                        GiaTrungThau = c.Double(nullable: false),
                        HinhThucLuaChonNhaThau = c.String(),
                        GiaTriHopDong = c.Double(nullable: false),
                        NgayKyHopDong = c.String(),
                        GiaTriQuyetToan = c.Double(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        IdDeXuat = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DeXuatQuanLyHopDongXayDung", t => t.IdDeXuat, cascadeDelete: true)
                .Index(t => t.IdDeXuat);
            
            CreateTable(
                "dbo.Portal_DeXuatQuanLyHopDongXayDung",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        IdCoQuanBanHanh = c.Int(),
                        NgayThangVanBan = c.DateTime(),
                        SoHieuVanBan = c.String(maxLength: 256),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecNhanCong",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaHieu = c.String(),
                        Vung = c.String(),
                        KhuVuc = c.String(),
                        Huyen = c.String(),
                        Nhom = c.String(),
                        LoaiCongViec = c.String(),
                        CapBac = c.String(),
                        TrinhDo = c.String(),
                        DieuKienLamViec = c.String(),
                        DonVi = c.String(),
                        DonGia = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        IdDeXuat = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DeXuatGIaNhanCong", t => t.IdDeXuat, cascadeDelete: true)
                .Index(t => t.IdDeXuat);
            
            CreateTable(
                "dbo.Portal_DeXuatGIaNhanCong",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenBangGia = c.String(nullable: false, maxLength: 256),
                        IdCoQuanBanHanh = c.Int(),
                        NgayThangVanBan = c.DateTime(),
                        SoHieuVanBan = c.String(maxLength: 256),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecSuatVonDauTu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaHieu = c.String(),
                        LoaiCongTrinh = c.String(),
                        NhomCongTrinh = c.String(),
                        CongTrinh = c.String(),
                        DonVi = c.String(),
                        SuatVonDauTu = c.String(),
                        ChiPhiXayDung = c.Double(nullable: false),
                        ChiPhiThietBi = c.Double(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        IdDeXuat = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DeXuatSuatVonDauTu", t => t.IdDeXuat, cascadeDelete: true)
                .Index(t => t.IdDeXuat);
            
            CreateTable(
                "dbo.Portal_DeXuatSuatVonDauTu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenSuatVonDauTu = c.String(nullable: false, maxLength: 256),
                        IdCoQuanBanHanh = c.Int(),
                        NgayThangVanBan = c.DateTime(),
                        SoHieuVanBan = c.String(maxLength: 256),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecVatLieu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaHieu = c.String(),
                        Huyen = c.String(),
                        NhomVatLieu = c.String(),
                        TenVatLieu = c.String(),
                        DonViTinh = c.String(),
                        ChiTieuKyThuat = c.String(),
                        QuyCach = c.String(),
                        ThuongHieu = c.String(),
                        XuatXu = c.String(),
                        DieuKienThuongMai = c.String(),
                        VanChuyen = c.String(),
                        Gia = c.Double(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        IdDeXuat = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DeXuatGiaVatLieu", t => t.IdDeXuat, cascadeDelete: true)
                .Index(t => t.IdDeXuat);
            
            CreateTable(
                "dbo.Portal_DeXuatGiaVatLieu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenBangGia = c.String(nullable: false, maxLength: 256),
                        IdCoQuanBanHanh = c.Int(),
                        NgayThangVanBan = c.DateTime(),
                        SoHieuVanBan = c.String(maxLength: 256),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc);
            
            AddColumn("dbo.Portal_CongViecDonGia", "CreatedDate", c => c.DateTime());
            AddColumn("dbo.Portal_CongViecDonGia", "CreatedBy", c => c.String(maxLength: 256));
            AddColumn("dbo.Portal_CongViecDonGia", "UpdatedDate", c => c.DateTime());
            AddColumn("dbo.Portal_CongViecDonGia", "UpdatedBy", c => c.String(maxLength: 256));
            AddColumn("dbo.Portal_CongViecDonGia", "Order", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", c => c.Int());
            AlterColumn("dbo.Portal_DeXuatDonGia", "NgayThangVanBan", c => c.DateTime());
            AlterColumn("dbo.Portal_DeXuatDonGia", "SoHieuVanBan", c => c.String(maxLength: 256));
            CreateIndex("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh");
            AddForeignKey("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatGiaVatLieu", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatGiaVatLieu", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_CongViecVatLieu", "IdDeXuat", "dbo.Portal_DeXuatGiaVatLieu");
            DropForeignKey("dbo.Portal_DeXuatSuatVonDauTu", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_CongViecSuatVonDauTu", "IdDeXuat", "dbo.Portal_DeXuatSuatVonDauTu");
            DropForeignKey("dbo.Portal_DeXuatSuatVonDauTu", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatGIaNhanCong", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatGIaNhanCong", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_CongViecNhanCong", "IdDeXuat", "dbo.Portal_DeXuatGIaNhanCong");
            DropForeignKey("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_CongViecHopDongXayDung", "IdDeXuat", "dbo.Portal_DeXuatQuanLyHopDongXayDung");
            DropForeignKey("dbo.Portal_DeXuatQuanLyHopDongXayDung", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_DeXuatCaMayVaTBTC", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatCaMayVaTBTC", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_CongViecGiaCaMayVaTBTC", "IdDeXuat", "dbo.Portal_DeXuatCaMayVaTBTC");
            DropForeignKey("dbo.Portal_DeXuatChiSoGia", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_CongViecChiSoGia", "IdDeXuat", "dbo.Portal_DeXuatChiSoGia");
            DropForeignKey("dbo.Portal_DeXuatChiSoGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropIndex("dbo.Portal_DeXuatGiaVatLieu", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DeXuatGiaVatLieu", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecVatLieu", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_DeXuatSuatVonDauTu", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DeXuatSuatVonDauTu", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecSuatVonDauTu", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_DeXuatGIaNhanCong", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DeXuatGIaNhanCong", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecNhanCong", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_DeXuatQuanLyHopDongXayDung", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DeXuatQuanLyHopDongXayDung", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecHopDongXayDung", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_DeXuatCaMayVaTBTC", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DeXuatCaMayVaTBTC", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecGiaCaMayVaTBTC", new[] { "IdDeXuat" });
            DropIndex("dbo.Portal_DeXuatDonGia", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_DeXuatChiSoGia", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DeXuatChiSoGia", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecChiSoGia", new[] { "IdDeXuat" });
            AlterColumn("dbo.Portal_DeXuatDonGia", "SoHieuVanBan", c => c.String(nullable: false, maxLength: 256));
            AlterColumn("dbo.Portal_DeXuatDonGia", "NgayThangVanBan", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", c => c.Int(nullable: false));
            DropColumn("dbo.Portal_CongViecDonGia", "Order");
            DropColumn("dbo.Portal_CongViecDonGia", "UpdatedBy");
            DropColumn("dbo.Portal_CongViecDonGia", "UpdatedDate");
            DropColumn("dbo.Portal_CongViecDonGia", "CreatedBy");
            DropColumn("dbo.Portal_CongViecDonGia", "CreatedDate");
            DropTable("dbo.Portal_DeXuatGiaVatLieu");
            DropTable("dbo.Portal_CongViecVatLieu");
            DropTable("dbo.Portal_DeXuatSuatVonDauTu");
            DropTable("dbo.Portal_CongViecSuatVonDauTu");
            DropTable("dbo.Portal_DeXuatGIaNhanCong");
            DropTable("dbo.Portal_CongViecNhanCong");
            DropTable("dbo.Portal_DeXuatQuanLyHopDongXayDung");
            DropTable("dbo.Portal_CongViecHopDongXayDung");
            DropTable("dbo.Portal_DeXuatCaMayVaTBTC");
            DropTable("dbo.Portal_CongViecGiaCaMayVaTBTC");
            DropTable("dbo.Portal_DeXuatChiSoGia");
            DropTable("dbo.Portal_CongViecChiSoGia");
            RenameIndex(table: "dbo.Portal_CongViecDonGia", name: "IX_IdDeXuat", newName: "IX_IdDeXuatDonGia");
            RenameColumn(table: "dbo.Portal_CongViecDonGia", name: "IdDeXuat", newName: "IdDeXuatDonGia");
            CreateIndex("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh");
            AddForeignKey("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id", cascadeDelete: true);
        }
    }
}
