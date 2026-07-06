namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DXDinhMuc : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXCMDinhMuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        NoiDung = c.String(),
                        GhiChu = c.String(),
                        IdDinhMuc = c.Int(),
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
                .ForeignKey("dbo.Portal_DXCMDinhMuc", t => t.ParentId)
                .ForeignKey("dbo.Portal_DXDinhMuc", t => t.IdDinhMuc)
                .Index(t => t.IdDinhMuc)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.Portal_DXDinhMuc",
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
                "dbo.Portal_DXCVDinhMuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonVi = c.String(),
                        IDChuongMuc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXCMDinhMuc", t => t.IDChuongMuc, cascadeDelete: true)
                .Index(t => t.IDChuongMuc);
            
            CreateTable(
                "dbo.Portal_DXDinhMucTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDinhMuc = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DXHPDinhMuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(),
                        DonVi = c.String(),
                        KhoiLuong = c.Double(),
                        LoaiHaoPhi = c.Int(nullable: false),
                        IDCongViec = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXCVDinhMuc", t => t.IDCongViec, cascadeDelete: true)
                .Index(t => t.IDCongViec);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DXHPDinhMuc", "IDCongViec", "dbo.Portal_DXCVDinhMuc");
            DropForeignKey("dbo.Portal_DXCVDinhMuc", "IDChuongMuc", "dbo.Portal_DXCMDinhMuc");
            DropForeignKey("dbo.Portal_DXCMDinhMuc", "IdDinhMuc", "dbo.Portal_DXDinhMuc");
            DropForeignKey("dbo.Portal_DXDinhMuc", "IdTrangThai", "dbo.Portal_DanhMucTrangThaiDinhMuc");
            DropForeignKey("dbo.Portal_DXCMDinhMuc", "ParentId", "dbo.Portal_DXCMDinhMuc");
            DropIndex("dbo.Portal_DXHPDinhMuc", new[] { "IDCongViec" });
            DropIndex("dbo.Portal_DXCVDinhMuc", new[] { "IDChuongMuc" });
            DropIndex("dbo.Portal_DXDinhMuc", new[] { "IdTrangThai" });
            DropIndex("dbo.Portal_DXCMDinhMuc", new[] { "ParentId" });
            DropIndex("dbo.Portal_DXCMDinhMuc", new[] { "IdDinhMuc" });
            DropTable("dbo.Portal_DXHPDinhMuc");
            DropTable("dbo.Portal_DXDinhMucTapTins");
            DropTable("dbo.Portal_DXCVDinhMuc");
            DropTable("dbo.Portal_DXDinhMuc");
            DropTable("dbo.Portal_DXCMDinhMuc");
        }
    }
}
