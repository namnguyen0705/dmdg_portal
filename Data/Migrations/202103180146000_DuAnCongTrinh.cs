namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DuAnCongTrinh : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CapCongTrinhs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.DuAnCongTrinhChiPhis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdDuAn = c.Int(nullable: false),
                        NoiDung = c.String(),
                        GiaTriTruocThue = c.Double(),
                        ThueGTGT = c.Double(),
                        GiaTriSauThue = c.Double(),
                        LoaiChiPhi = c.Int(nullable: false),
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
                .ForeignKey("dbo.DuAnCongTrinhs", t => t.IdDuAn, cascadeDelete: true)
                .Index(t => t.IdDuAn);
            
            CreateTable(
                "dbo.DuAnCongTrinhs",
                c => new
                    {
                        IdDuAn = c.Int(nullable: false, identity: true),
                        TenDuAn = c.String(),
                        IdGiaiDoanDuAn = c.Int(),
                        ThoiDiemXayDung = c.Int(),
                        DuaVaoSuDungNam = c.Int(),
                        DuaVaoSuDungThang = c.Int(),
                        DiaDiem = c.String(),
                        ChuDauTu = c.String(),
                        HinhThucDauTu = c.String(),
                        NguonVon = c.String(),
                        IdLoaiCongTrinh = c.Int(),
                        IdCapCongTrinh = c.Int(),
                        IdNhomCongTrinh = c.Int(),
                        QuyMoCongSuatThietKeDonVi = c.String(),
                        QuyMoCongSuatThietKeGiaTri = c.Double(),
                        QuyChuanApDung = c.String(),
                        TieuChuanApDung = c.String(),
                        TMDT = c.Double(),
                        SuatDauTuDonVi = c.String(),
                        SuatDauTuGiaTri = c.Double(),
                        Order = c.Int(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.IdDuAn)
                .ForeignKey("dbo.CapCongTrinhs", t => t.IdCapCongTrinh)
                .ForeignKey("dbo.GiaiDoanDuAns", t => t.IdGiaiDoanDuAn)
                .ForeignKey("dbo.LoaiCongTrinhs", t => t.IdLoaiCongTrinh)
                .ForeignKey("dbo.NhomCongTrinhs", t => t.IdNhomCongTrinh)
                .Index(t => t.IdGiaiDoanDuAn)
                .Index(t => t.IdLoaiCongTrinh)
                .Index(t => t.IdCapCongTrinh)
                .Index(t => t.IdNhomCongTrinh);
            
            CreateTable(
                "dbo.GiaiDoanDuAns",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.LoaiCongTrinhs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.NhomCongTrinhs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DuAnCongTrinhChiPhis", "IdDuAn", "dbo.DuAnCongTrinhs");
            DropForeignKey("dbo.DuAnCongTrinhs", "IdNhomCongTrinh", "dbo.NhomCongTrinhs");
            DropForeignKey("dbo.DuAnCongTrinhs", "IdLoaiCongTrinh", "dbo.LoaiCongTrinhs");
            DropForeignKey("dbo.DuAnCongTrinhs", "IdGiaiDoanDuAn", "dbo.GiaiDoanDuAns");
            DropForeignKey("dbo.DuAnCongTrinhs", "IdCapCongTrinh", "dbo.CapCongTrinhs");
            DropIndex("dbo.DuAnCongTrinhs", new[] { "IdNhomCongTrinh" });
            DropIndex("dbo.DuAnCongTrinhs", new[] { "IdCapCongTrinh" });
            DropIndex("dbo.DuAnCongTrinhs", new[] { "IdLoaiCongTrinh" });
            DropIndex("dbo.DuAnCongTrinhs", new[] { "IdGiaiDoanDuAn" });
            DropIndex("dbo.DuAnCongTrinhChiPhis", new[] { "IdDuAn" });
            DropTable("dbo.NhomCongTrinhs");
            DropTable("dbo.LoaiCongTrinhs");
            DropTable("dbo.GiaiDoanDuAns");
            DropTable("dbo.DuAnCongTrinhs");
            DropTable("dbo.DuAnCongTrinhChiPhis");
            DropTable("dbo.CapCongTrinhs");
        }
    }
}
