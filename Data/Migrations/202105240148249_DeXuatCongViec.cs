namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeXuatCongViec : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXCongViecGiaCaMayVaTBTC",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDeXuat = c.Int(nullable: false),
                        MaHieu = c.String(),
                        MayVaThietBiThiCong = c.String(),
                        KhauHao = c.Double(),
                        SuaChua = c.Double(),
                        ChiPhiKhac = c.Double(),
                        TieuHaoNhienLieuNangLuong = c.Double(),
                        NhanCongDkMay = c.Double(),
                        CPNhienLieuNangLuong = c.Double(),
                        ChiPhiTienLuong = c.Double(),
                        TongSo = c.Double(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXGiaMayThiCong", t => t.IDDeXuat, cascadeDelete: true)
                .Index(t => t.IDDeXuat);
            
            CreateTable(
                "dbo.Portal_DXCongViecHopDongXayDung",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDeXuat = c.Int(nullable: false),
                        GoiThau = c.String(),
                        DuAn = c.String(),
                        DiaDiem = c.String(),
                        TongMucDauTu = c.Double(),
                        GiaGoiThau = c.Double(),
                        GiaTrungThau = c.Double(),
                        HinhThucLuaChonNhaThau = c.String(),
                        GiaTriHopDong = c.Double(),
                        NgayKyHopDong = c.String(),
                        GiaTriQuyetToan = c.Double(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXHopDongXayDung", t => t.IDDeXuat, cascadeDelete: true)
                .Index(t => t.IDDeXuat);
            
            CreateTable(
                "dbo.Portal_DXCongViecNhanCong",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDeXuat = c.Int(nullable: false),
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
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXGiaNhanCong", t => t.IDDeXuat, cascadeDelete: true)
                .Index(t => t.IDDeXuat);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DXCongViecNhanCong", "IDDeXuat", "dbo.Portal_DXGiaNhanCong");
            DropForeignKey("dbo.Portal_DXCongViecHopDongXayDung", "IDDeXuat", "dbo.Portal_DXHopDongXayDung");
            DropForeignKey("dbo.Portal_DXCongViecGiaCaMayVaTBTC", "IDDeXuat", "dbo.Portal_DXGiaMayThiCong");
            DropIndex("dbo.Portal_DXCongViecNhanCong", new[] { "IDDeXuat" });
            DropIndex("dbo.Portal_DXCongViecHopDongXayDung", new[] { "IDDeXuat" });
            DropIndex("dbo.Portal_DXCongViecGiaCaMayVaTBTC", new[] { "IDDeXuat" });
            DropTable("dbo.Portal_DXCongViecNhanCong");
            DropTable("dbo.Portal_DXCongViecHopDongXayDung");
            DropTable("dbo.Portal_DXCongViecGiaCaMayVaTBTC");
        }
    }
}
