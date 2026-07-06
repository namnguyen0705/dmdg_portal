namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_tables_for_dexuatdinhmuc : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LoaiCongTrinh = c.String(maxLength: 500),
                        ChiPhiXayDungVaThietBi = c.Double(),
                        ChiPhiXayDung = c.Double(),
                        ChiPhiThietBi = c.Double(),
                        DinhMucChiPhi = c.Double(),
                        HeSoDieuChinh = c.Double(),
                        IdDinhMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DinhMuc", t => t.IdDinhMuc, cascadeDelete: true)
                .Index(t => t.IdDinhMuc);
            
            CreateTable(
                "dbo.Portal_DinhMuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenDinhMuc = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        DuongDanFile = c.String(maxLength: 256),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThaiDinhMuc = c.Int(nullable: false),
                        IdLoaiDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh, cascadeDelete: true)
                .ForeignKey("dbo.Portal_LoaiDinhMuc", t => t.IdLoaiDinhMuc, cascadeDelete: true)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThaiDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc)
                .Index(t => t.IdTrangThaiDinhMuc)
                .Index(t => t.IdLoaiDinhMuc);
            
            CreateTable(
                "dbo.Portal_LoaiDinhMuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenLoaiDinhMuc = c.String(nullable: false, maxLength: 500),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DanhMucHieuLucDinhMuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenHieuLuc = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DanhMucTrangThaiDinhMuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenTrangThai = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_CongViecDinhMuc_ChiPhiTKXD",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ParentId = c.Int(),
                        LoaiCongTrinh = c.String(maxLength: 500),
                        CapCongTrinh = c.String(maxLength: 500),
                        ChiPhiXayDung = c.Double(),
                        DinhMucChiPhiTheoCPXD = c.Double(),
                        DinhMucChiPhiTheoCPTB = c.Double(),
                        GiaTriTuyetDoi = c.Double(),
                        HeSoDieuChinh1 = c.Double(),
                        HeSoDieuChinh2 = c.Double(),
                        HeSoDieuChinhThuN = c.Double(),
                        IdDinhMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DinhMuc", t => t.IdDinhMuc, cascadeDelete: true)
                .ForeignKey("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", t => t.ParentId)
                .Index(t => t.ParentId)
                .Index(t => t.IdDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecDinhMuc_DuToanXayDung",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ParentId = c.Int(),
                        ThanhPhanHaoPhi = c.String(maxLength: 500),
                        TenCongTac = c.String(maxLength: 500),
                        MaHieu = c.String(maxLength: 500),
                        LoaiCongTrinh = c.String(maxLength: 500),
                        NhomCongTrinh = c.String(maxLength: 500),
                        DonViTinh = c.String(maxLength: 500),
                        DonVi = c.String(maxLength: 500),
                        KhoiLuong = c.Double(),
                        CongNghe = c.String(maxLength: 500),
                        ThongSoKyThuat = c.String(maxLength: 500),
                        HangMucBoPhanKetCau = c.String(maxLength: 500),
                        CongTacXayDung = c.String(maxLength: 500),
                        IdDinhMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DinhMuc", t => t.IdDinhMuc, cascadeDelete: true)
                .ForeignKey("dbo.Portal_CongViecDinhMuc_DuToanXayDung", t => t.ParentId)
                .Index(t => t.ParentId)
                .Index(t => t.IdDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecDinhMuc_NSLD",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ParentId = c.Int(),
                        NhanCong = c.String(maxLength: 500),
                        MaHieu = c.String(maxLength: 500),
                        LoaiCongTrinh = c.String(maxLength: 500),
                        NhomCongTrinh = c.String(maxLength: 500),
                        DonViTinh = c.String(maxLength: 500),
                        DonVi = c.String(maxLength: 500),
                        KhoiLuong = c.Double(),
                        CongNghe = c.String(maxLength: 500),
                        ThongSoKyThuat = c.String(maxLength: 500),
                        HangMucBoPhanKetCau = c.String(maxLength: 500),
                        CongTacXayDung = c.String(maxLength: 500),
                        IdDinhMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DinhMuc", t => t.IdDinhMuc, cascadeDelete: true)
                .ForeignKey("dbo.Portal_CongViecDinhMuc_NSLD", t => t.ParentId)
                .Index(t => t.ParentId)
                .Index(t => t.IdDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecDinhMuc_NSMVaTBTC",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ParentId = c.Int(),
                        MayThiBiThiCongSuDung = c.String(maxLength: 500),
                        MaHieu = c.String(maxLength: 500),
                        LoaiCongTrinh = c.String(maxLength: 500),
                        NhomCongTrinh = c.String(maxLength: 500),
                        DonViTinh = c.String(maxLength: 500),
                        DonVi = c.String(maxLength: 500),
                        KhoiLuong = c.Double(),
                        CongNghe = c.String(maxLength: 500),
                        ThongSoKyThuat = c.String(maxLength: 500),
                        HangMucBoPhanKetCau = c.String(maxLength: 500),
                        CongTacXayDung = c.String(maxLength: 500),
                        IdDinhMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DinhMuc", t => t.IdDinhMuc, cascadeDelete: true)
                .ForeignKey("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", t => t.ParentId)
                .Index(t => t.ParentId)
                .Index(t => t.IdDinhMuc);
            
            CreateTable(
                "dbo.Portal_CongViecDinhMucVatLieu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ParentId = c.Int(),
                        VatLieuXayDung = c.String(maxLength: 500),
                        MaHieu = c.String(maxLength: 500),
                        LoaiCongTrinh = c.String(maxLength: 500),
                        NhomCongTrinh = c.String(maxLength: 500),
                        DonViTinh = c.String(maxLength: 500),
                        DonVi = c.String(maxLength: 500),
                        KhoiLuong = c.Double(),
                        CongNghe = c.String(maxLength: 500),
                        ThongSoKyThuat = c.String(maxLength: 500),
                        HangMucBoPhanKetCau = c.String(maxLength: 500),
                        CongTacXayDung = c.String(maxLength: 500),
                        IdDinhMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DinhMuc", t => t.IdDinhMuc, cascadeDelete: true)
                .ForeignKey("dbo.Portal_CongViecDinhMucVatLieu", t => t.ParentId)
                .Index(t => t.ParentId)
                .Index(t => t.IdDinhMuc);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_CongViecDinhMucVatLieu", "ParentId", "dbo.Portal_CongViecDinhMucVatLieu");
            DropForeignKey("dbo.Portal_CongViecDinhMucVatLieu", "IdDinhMuc", "dbo.Portal_DinhMuc");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", "ParentId", "dbo.Portal_CongViecDinhMuc_NSMVaTBTC");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", "IdDinhMuc", "dbo.Portal_DinhMuc");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_NSLD", "ParentId", "dbo.Portal_CongViecDinhMuc_NSLD");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_NSLD", "IdDinhMuc", "dbo.Portal_DinhMuc");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_DuToanXayDung", "ParentId", "dbo.Portal_CongViecDinhMuc_DuToanXayDung");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_DuToanXayDung", "IdDinhMuc", "dbo.Portal_DinhMuc");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "ParentId", "dbo.Portal_CongViecDinhMuc_ChiPhiTKXD");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "IdDinhMuc", "dbo.Portal_DinhMuc");
            DropForeignKey("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", "IdDinhMuc", "dbo.Portal_DinhMuc");
            DropForeignKey("dbo.Portal_DinhMuc", "IdTrangThaiDinhMuc", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DinhMuc", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_DinhMuc", "IdLoaiDinhMuc", "dbo.Portal_LoaiDinhMuc");
            DropForeignKey("dbo.Portal_DinhMuc", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropIndex("dbo.Portal_CongViecDinhMucVatLieu", new[] { "IdDinhMuc" });
            DropIndex("dbo.Portal_CongViecDinhMucVatLieu", new[] { "ParentId" });
            DropIndex("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", new[] { "IdDinhMuc" });
            DropIndex("dbo.Portal_CongViecDinhMuc_NSMVaTBTC", new[] { "ParentId" });
            DropIndex("dbo.Portal_CongViecDinhMuc_NSLD", new[] { "IdDinhMuc" });
            DropIndex("dbo.Portal_CongViecDinhMuc_NSLD", new[] { "ParentId" });
            DropIndex("dbo.Portal_CongViecDinhMuc_DuToanXayDung", new[] { "IdDinhMuc" });
            DropIndex("dbo.Portal_CongViecDinhMuc_DuToanXayDung", new[] { "ParentId" });
            DropIndex("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", new[] { "IdDinhMuc" });
            DropIndex("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", new[] { "ParentId" });
            DropIndex("dbo.Portal_DinhMuc", new[] { "IdLoaiDinhMuc" });
            DropIndex("dbo.Portal_DinhMuc", new[] { "IdTrangThaiDinhMuc" });
            DropIndex("dbo.Portal_DinhMuc", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DinhMuc", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep", new[] { "IdDinhMuc" });
            DropTable("dbo.Portal_CongViecDinhMucVatLieu");
            DropTable("dbo.Portal_CongViecDinhMuc_NSMVaTBTC");
            DropTable("dbo.Portal_CongViecDinhMuc_NSLD");
            DropTable("dbo.Portal_CongViecDinhMuc_DuToanXayDung");
            DropTable("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD");
            DropTable("dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropTable("dbo.Portal_DanhMucHieuLucDinhMuc");
            DropTable("dbo.Portal_LoaiDinhMuc");
            DropTable("dbo.Portal_DinhMuc");
            DropTable("dbo.Portal_CongViecDinhMuc_ChiPhiGianTiep");
        }
    }
}
