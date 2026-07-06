namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeXuat : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXChiSoGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        HieuLuc = c.DateTime(),
                        DuongDanFile = c.String(),
                        DuongDanFileEx = c.String(),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        TenCoQuanBanHanh = c.String(),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThai = c.Int(nullable: false),
                        DaImportFile = c.Boolean(nullable: false),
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
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThai, cascadeDelete: true)
                .Index(t => t.IdTrangThai);
            
            CreateTable(
                "dbo.Portal_DXCMDonGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        NoiDung = c.String(),
                        GhiChu = c.String(),
                        CongViecLienQuan = c.String(),
                        MaCha = c.String(),
                        IdDonGia = c.Int(),
                        ParentId = c.Int(),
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
                .ForeignKey("dbo.Portal_DXCMDonGia", t => t.ParentId)
                .ForeignKey("dbo.Portal_DXDonGia", t => t.IdDonGia)
                .Index(t => t.IdDonGia)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.Portal_DXDonGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        HieuLuc = c.DateTime(),
                        DuongDanFile = c.String(),
                        DuongDanFileEx = c.String(),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        TenCoQuanBanHanh = c.String(),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThai = c.Int(nullable: false),
                        DaImportFile = c.Boolean(nullable: false),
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
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThai, cascadeDelete: true)
                .Index(t => t.IdTrangThai);
            
            CreateTable(
                "dbo.Portal_DXCVDonGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonVi = c.String(),
                        VatLieu = c.Double(),
                        NhanCong = c.Double(),
                        MayThiCong = c.Double(),
                        DonGia = c.Double(),
                        IDChuongMuc = c.Int(nullable: false),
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
                .ForeignKey("dbo.Portal_DXCMDonGia", t => t.IDChuongMuc, cascadeDelete: true)
                .Index(t => t.IDChuongMuc);
            
            CreateTable(
                "dbo.Portal_DXGiaMayThiCong",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        HieuLuc = c.DateTime(),
                        DuongDanFile = c.String(),
                        DuongDanFileEx = c.String(),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        TenCoQuanBanHanh = c.String(),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThai = c.Int(nullable: false),
                        DaImportFile = c.Boolean(nullable: false),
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
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThai, cascadeDelete: true)
                .Index(t => t.IdTrangThai);
            
            CreateTable(
                "dbo.Portal_DXGiaNhanCong",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        HieuLuc = c.DateTime(),
                        DuongDanFile = c.String(),
                        DuongDanFileEx = c.String(),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        TenCoQuanBanHanh = c.String(),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThai = c.Int(nullable: false),
                        DaImportFile = c.Boolean(nullable: false),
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
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThai, cascadeDelete: true)
                .Index(t => t.IdTrangThai);
            
            CreateTable(
                "dbo.Portal_DXGiaVatLieu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        HieuLuc = c.DateTime(),
                        DuongDanFile = c.String(),
                        DuongDanFileEx = c.String(),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        TenCoQuanBanHanh = c.String(),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThai = c.Int(nullable: false),
                        DaImportFile = c.Boolean(nullable: false),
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
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThai, cascadeDelete: true)
                .Index(t => t.IdTrangThai);
            
            CreateTable(
                "dbo.Portal_DXHopDongXayDung",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        HieuLuc = c.DateTime(),
                        DuongDanFile = c.String(),
                        DuongDanFileEx = c.String(),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        TenCoQuanBanHanh = c.String(),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThai = c.Int(nullable: false),
                        DaImportFile = c.Boolean(nullable: false),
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
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThai, cascadeDelete: true)
                .Index(t => t.IdTrangThai);
            
            CreateTable(
                "dbo.Portal_DXSuatVonDauTu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(nullable: false, maxLength: 256),
                        SoBanHanh = c.String(),
                        NgayBanHanh = c.DateTime(),
                        HieuLuc = c.DateTime(),
                        DuongDanFile = c.String(),
                        DuongDanFileEx = c.String(),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        TenCoQuanBanHanh = c.String(),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        IdTrangThai = c.Int(nullable: false),
                        DaImportFile = c.Boolean(nullable: false),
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
                .ForeignKey("dbo.Portal_DanhMucTrangThaiDinhMuc", t => t.IdTrangThai, cascadeDelete: true)
                .Index(t => t.IdTrangThai);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DXSuatVonDauTu", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DXHopDongXayDung", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DXGiaVatLieu", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DXGiaNhanCong", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DXGiaMayThiCong", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DXCVDonGia", "IDChuongMuc", "dbo.Portal_DXCMDonGia");
            DropForeignKey("dbo.Portal_DXCMDonGia", "IdDonGia", "dbo.Portal_DXDonGia");
            DropForeignKey("dbo.Portal_DXDonGia", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DXCMDonGia", "ParentId", "dbo.Portal_DXCMDonGia");
            DropForeignKey("dbo.Portal_DXChiSoGia", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropIndex("dbo.Portal_DXSuatVonDauTu", new[] { "IdTrangThai" });
            DropIndex("dbo.Portal_DXHopDongXayDung", new[] { "IdTrangThai" });
            DropIndex("dbo.Portal_DXGiaVatLieu", new[] { "IdTrangThai" });
            DropIndex("dbo.Portal_DXGiaNhanCong", new[] { "IdTrangThai" });
            DropIndex("dbo.Portal_DXGiaMayThiCong", new[] { "IdTrangThai" });
            DropIndex("dbo.Portal_DXCVDonGia", new[] { "IDChuongMuc" });
            DropIndex("dbo.Portal_DXDonGia", new[] { "IdTrangThai" });
            DropIndex("dbo.Portal_DXCMDonGia", new[] { "ParentId" });
            DropIndex("dbo.Portal_DXCMDonGia", new[] { "IdDonGia" });
            DropIndex("dbo.Portal_DXChiSoGia", new[] { "IdTrangThai" });
            DropTable("dbo.Portal_DXSuatVonDauTu");
            DropTable("dbo.Portal_DXHopDongXayDung");
            DropTable("dbo.Portal_DXGiaVatLieu");
            DropTable("dbo.Portal_DXGiaNhanCong");
            DropTable("dbo.Portal_DXGiaMayThiCong");
            DropTable("dbo.Portal_DXCVDonGia");
            DropTable("dbo.Portal_DXDonGia");
            DropTable("dbo.Portal_DXCMDonGia");
            DropTable("dbo.Portal_DXChiSoGia");
        }
    }
}
