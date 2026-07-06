namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DXCVSuatVonDauTu : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXSVDTBoPhan",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDeXuat = c.Int(nullable: false),
                        MaHieu = c.String(),
                        CoQuanCongBo = c.String(),
                        PhamVi = c.String(),
                        SoHieu = c.String(),
                        NgayThangVanBan = c.String(),
                        HieuLuc = c.String(),
                        LoaiCongTrinh = c.String(),
                        NhomCongTrinh = c.String(),
                        CongTrinh = c.String(),
                        BoPhanKetCau = c.Double(),
                        DonVi = c.String(),
                        GiaBoPhanKetCau = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXSuatVonDauTu", t => t.IDDeXuat, cascadeDelete: true)
                .Index(t => t.IDDeXuat);
            
            CreateTable(
                "dbo.Portal_DXSVDTXayDung",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDeXuat = c.Int(nullable: false),
                        MaHieu = c.String(),
                        CoQuanCongBo = c.String(),
                        PhamVi = c.String(),
                        SoHieu = c.String(),
                        NgayThangVanBan = c.String(),
                        HieuLuc = c.String(),
                        LoaiCongTrinh = c.String(),
                        NhomCongTrinh = c.String(),
                        CongTrinh = c.String(),
                        DonVi = c.String(),
                        SuatVonDauTu = c.String(),
                        ChiPhiXayDung = c.Double(),
                        ChiPhiThietBi = c.Double(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXSuatVonDauTu", t => t.IDDeXuat, cascadeDelete: true)
                .Index(t => t.IDDeXuat);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DXSVDTXayDung", "IDDeXuat", "dbo.Portal_DXSuatVonDauTu");
            DropForeignKey("dbo.Portal_DXSVDTBoPhan", "IDDeXuat", "dbo.Portal_DXSuatVonDauTu");
            DropIndex("dbo.Portal_DXSVDTXayDung", new[] { "IDDeXuat" });
            DropIndex("dbo.Portal_DXSVDTBoPhan", new[] { "IDDeXuat" });
            DropTable("dbo.Portal_DXSVDTXayDung");
            DropTable("dbo.Portal_DXSVDTBoPhan");
        }
    }
}
