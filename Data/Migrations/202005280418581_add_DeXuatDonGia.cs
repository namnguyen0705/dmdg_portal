namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_DeXuatDonGia : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_CongViecDonGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaHieu = c.String(),
                        Vung = c.String(),
                        KhuVuc = c.String(),
                        Nhom = c.Int(nullable: false),
                        LoaiCongViec = c.String(),
                        CapBac = c.String(),
                        TrinhDo = c.String(),
                        DieuKienLamViec = c.String(),
                        DonVi = c.String(),
                        DonGia = c.Double(nullable: false),
                        IdDeXuatDonGia = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DeXuatDonGia", t => t.IdDeXuatDonGia, cascadeDelete: true)
                .Index(t => t.IdDeXuatDonGia);
            
            CreateTable(
                "dbo.Portal_DeXuatDonGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenDonGia = c.String(nullable: false, maxLength: 256),
                        IdCoQuanBanHanh = c.Int(nullable: false),
                        NgayThangVanBan = c.DateTime(nullable: false),
                        SoHieuVanBan = c.String(nullable: false, maxLength: 256),
                        IdHieuLucDinhMuc = c.Int(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalCoQuanBanHanhs", t => t.IdCoQuanBanHanh, cascadeDelete: true)
                .ForeignKey("dbo.Portal_DanhMucHieuLucDinhMuc", t => t.IdHieuLucDinhMuc, cascadeDelete: true)
                .Index(t => t.IdCoQuanBanHanh)
                .Index(t => t.IdHieuLucDinhMuc);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DeXuatDonGia", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropForeignKey("dbo.Portal_DeXuatDonGia", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropForeignKey("dbo.Portal_CongViecDonGia", "IdDeXuatDonGia", "dbo.Portal_DeXuatDonGia");
            DropIndex("dbo.Portal_DeXuatDonGia", new[] { "IdHieuLucDinhMuc" });
            DropIndex("dbo.Portal_DeXuatDonGia", new[] { "IdCoQuanBanHanh" });
            DropIndex("dbo.Portal_CongViecDonGia", new[] { "IdDeXuatDonGia" });
            DropTable("dbo.Portal_DeXuatDonGia");
            DropTable("dbo.Portal_CongViecDonGia");
        }
    }
}
