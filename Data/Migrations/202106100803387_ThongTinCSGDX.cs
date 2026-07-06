namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ThongTinCSGDX : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXChiSoGia_VLNCMTCs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDChiSoGia = c.Int(nullable: false),
                        KhuVuc = c.String(),
                        NamCongBo = c.Int(nullable: false),
                        TenCongTrinh = c.String(),
                        LoaiCongTrinh = c.String(),
                        Thang = c.Int(nullable: false),
                        Quy = c.Int(nullable: false),
                        VL = c.Double(nullable: false),
                        NC = c.Double(nullable: false),
                        MTC = c.Double(nullable: false),
                        ThangSoSanh = c.Int(nullable: false),
                        QuySoSanh = c.Int(nullable: false),
                        NamSoSanh = c.Int(nullable: false),
                        SoSanhVL = c.Double(nullable: false),
                        SoSanhNC = c.Double(nullable: false),
                        SoSanhMTC = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXChiSoGia", t => t.IDChiSoGia, cascadeDelete: true)
                .Index(t => t.IDChiSoGia);
            
            CreateTable(
                "dbo.Portal_DXChiSoGia_VLYCs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDChiSoGia = c.Int(nullable: false),
                        KhuVuc = c.String(),
                        NamCongBo = c.Int(nullable: false),
                        TenCongTrinh = c.String(),
                        LoaiCongTrinh = c.String(),
                        Thang = c.Int(nullable: false),
                        Quy = c.Int(nullable: false),
                        ThangSoSanh = c.Int(nullable: false),
                        QuySoSanh = c.Int(nullable: false),
                        NamSoSanh = c.Int(nullable: false),
                        ChiSoGiaSoSanh = c.Double(nullable: false),
                        ChiSoGia = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXChiSoGia", t => t.IDChiSoGia, cascadeDelete: true)
                .Index(t => t.IDChiSoGia);
            
            CreateTable(
                "dbo.Portal_DXChiSoGia_XayDungCongTrinhs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDChiSoGia = c.Int(nullable: false),
                        KhuVuc = c.String(),
                        NamCongBo = c.Int(nullable: false),
                        TenCongTrinh = c.String(),
                        LoaiCongTrinh = c.String(),
                        ChiSoGia = c.Double(nullable: false),
                        Thang = c.Int(nullable: false),
                        Quy = c.Int(nullable: false),
                        ThangSoSanh = c.Int(nullable: false),
                        QuySoSanh = c.Int(nullable: false),
                        NamSoSanh = c.Int(nullable: false),
                        ChiSoGiaSoSanh = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXChiSoGia", t => t.IDChiSoGia, cascadeDelete: true)
                .Index(t => t.IDChiSoGia);
            
            CreateTable(
                "dbo.Portal_DXChiSoGia_XayDungs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDChiSoGia = c.Int(nullable: false),
                        KhuVuc = c.String(),
                        NamCongBo = c.Int(nullable: false),
                        TenCongTrinh = c.String(),
                        LoaiCongTrinh = c.String(),
                        ChiSoGia = c.Double(nullable: false),
                        Thang = c.Int(nullable: false),
                        Quy = c.Int(nullable: false),
                        ThangSoSanh = c.Int(nullable: false),
                        QuySoSanh = c.Int(nullable: false),
                        NamSoSanh = c.Int(nullable: false),
                        ChiSoGiaSoSanh = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXChiSoGia", t => t.IDChiSoGia, cascadeDelete: true)
                .Index(t => t.IDChiSoGia);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DXChiSoGia_XayDungs", "IDChiSoGia", "dbo.Portal_DXChiSoGia");
            DropForeignKey("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "IDChiSoGia", "dbo.Portal_DXChiSoGia");
            DropForeignKey("dbo.Portal_DXChiSoGia_VLYCs", "IDChiSoGia", "dbo.Portal_DXChiSoGia");
            DropForeignKey("dbo.Portal_DXChiSoGia_VLNCMTCs", "IDChiSoGia", "dbo.Portal_DXChiSoGia");
            DropIndex("dbo.Portal_DXChiSoGia_XayDungs", new[] { "IDChiSoGia" });
            DropIndex("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", new[] { "IDChiSoGia" });
            DropIndex("dbo.Portal_DXChiSoGia_VLYCs", new[] { "IDChiSoGia" });
            DropIndex("dbo.Portal_DXChiSoGia_VLNCMTCs", new[] { "IDChiSoGia" });
            DropTable("dbo.Portal_DXChiSoGia_XayDungs");
            DropTable("dbo.Portal_DXChiSoGia_XayDungCongTrinhs");
            DropTable("dbo.Portal_DXChiSoGia_VLYCs");
            DropTable("dbo.Portal_DXChiSoGia_VLNCMTCs");
        }
    }
}
