namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TapTinDeXuat : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXChiSoGiaTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDChiSoGia = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DXGiaMayThiCongTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDBangGia = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DXGiaNhanCongTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDBangGia = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DXGiaVatLieuTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDBangGia = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DXHopDongXayDungTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDHopDongXayDung = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Portal_DXSuatVonDauTuTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDSuatVonDauTu = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Portal_DXSuatVonDauTuTapTins");
            DropTable("dbo.Portal_DXHopDongXayDungTapTins");
            DropTable("dbo.Portal_DXGiaVatLieuTapTins");
            DropTable("dbo.Portal_DXGiaNhanCongTapTins");
            DropTable("dbo.Portal_DXGiaMayThiCongTapTins");
            DropTable("dbo.Portal_DXChiSoGiaTapTins");
        }
    }
}
