namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeXuatCongViecGVL : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXCongViecVatLieu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDeXuat = c.Int(nullable: false),
                        MaHieu = c.String(),
                        Huyen = c.String(),
                        NhomVatLieu = c.String(),
                        TenVatLieu = c.String(),
                        DonViTinh = c.String(),
                        ChiTieuKyThuat = c.String(),
                        QuyCach = c.String(),
                        ThuongHieu = c.String(),
                        XuatXu = c.String(),
                        DieuKienThuongMai = c.String(),
                        VanChuyen = c.String(),
                        GiaChuaVAT = c.Double(),
                        GiaVAT = c.Double(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXGiaVatLieu", t => t.IDDeXuat, cascadeDelete: true)
                .Index(t => t.IDDeXuat);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DXCongViecVatLieu", "IDDeXuat", "dbo.Portal_DXGiaVatLieu");
            DropIndex("dbo.Portal_DXCongViecVatLieu", new[] { "IDDeXuat" });
            DropTable("dbo.Portal_DXCongViecVatLieu");
        }
    }
}
