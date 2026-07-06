namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditThongTinCSGDX : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "Thang", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "Quy", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "VL", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "NC", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "MTC", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "ThangSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "QuySoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "NamSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "SoSanhVL", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "SoSanhNC", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "SoSanhMTC", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "Thang", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "Quy", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "ThangSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "QuySoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "NamSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "ChiSoGiaSoSanh", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "ChiSoGia", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "ChiSoGia", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "Thang", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "Quy", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "ThangSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "QuySoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "NamSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "ChiSoGiaSoSanh", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "ChiSoGia", c => c.Double());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "Thang", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "Quy", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "ThangSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "QuySoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "NamSoSanh", c => c.Int());
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "ChiSoGiaSoSanh", c => c.Double());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "ChiSoGiaSoSanh", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "NamSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "QuySoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "ThangSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "Quy", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "Thang", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungs", "ChiSoGia", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "ChiSoGiaSoSanh", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "NamSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "QuySoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "ThangSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "Quy", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "Thang", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_XayDungCongTrinhs", "ChiSoGia", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "ChiSoGia", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "ChiSoGiaSoSanh", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "NamSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "QuySoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "ThangSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "Quy", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLYCs", "Thang", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "SoSanhMTC", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "SoSanhNC", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "SoSanhVL", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "NamSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "QuySoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "ThangSoSanh", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "MTC", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "NC", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "VL", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "Quy", c => c.Int(nullable: false));
            AlterColumn("dbo.Portal_DXChiSoGia_VLNCMTCs", "Thang", c => c.Int(nullable: false));
        }
    }
}
