namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DxTkSuatVonDauTu : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_DXSVDTXayDung", "IDDeXuat", "dbo.Portal_DXSuatVonDauTu");
            DropIndex("dbo.Portal_DXSVDTXayDung", new[] { "IDDeXuat" });
            RenameColumn(table: "dbo.Portal_DXSVDTBoPhan", name: "IDDeXuat", newName: "IdLoaiCongTrinh");
            RenameIndex(table: "dbo.Portal_DXSVDTBoPhan", name: "IX_IDDeXuat", newName: "IX_IdLoaiCongTrinh");
            CreateTable(
                "dbo.Portal_DXSVDTLoaiCongTrinh",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDeXuat = c.Int(nullable: false),
                        MaHieu = c.String(),
                        LoaiCongTrinh = c.String(),
                        NoiDung = c.String(),
                        GhiChu = c.String(),
                        IdParent = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Portal_DXSuatVonDauTu", t => t.IDDeXuat, cascadeDelete: true)
                .Index(t => t.IDDeXuat);
            
            AddColumn("dbo.Portal_DXSVDTXayDung", "IdLoaiCongTrinh", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DXSVDTXayDung", "GhiChu", c => c.String());
            AlterColumn("dbo.Portal_DXSVDTBoPhan", "GiaBoPhanKetCau", c => c.Double());
            AlterColumn("dbo.Portal_DXSVDTXayDung", "SuatVonDauTu", c => c.Double());
            CreateIndex("dbo.Portal_DXSVDTXayDung", "IdLoaiCongTrinh");
            AddForeignKey("dbo.Portal_DXSVDTXayDung", "IdLoaiCongTrinh", "dbo.Portal_DXSVDTLoaiCongTrinh", "Id", cascadeDelete: true);
            DropColumn("dbo.Portal_DXSVDTBoPhan", "CoQuanCongBo");
            DropColumn("dbo.Portal_DXSVDTBoPhan", "PhamVi");
            DropColumn("dbo.Portal_DXSVDTBoPhan", "SoHieu");
            DropColumn("dbo.Portal_DXSVDTBoPhan", "NgayThangVanBan");
            DropColumn("dbo.Portal_DXSVDTBoPhan", "HieuLuc");
            DropColumn("dbo.Portal_DXSVDTBoPhan", "LoaiCongTrinh");
            DropColumn("dbo.Portal_DXSVDTBoPhan", "NhomCongTrinh");
            DropColumn("dbo.Portal_DXSVDTBoPhan", "CongTrinh");
            DropColumn("dbo.Portal_DXSVDTXayDung", "IDDeXuat");
            DropColumn("dbo.Portal_DXSVDTXayDung", "CoQuanCongBo");
            DropColumn("dbo.Portal_DXSVDTXayDung", "PhamVi");
            DropColumn("dbo.Portal_DXSVDTXayDung", "SoHieu");
            DropColumn("dbo.Portal_DXSVDTXayDung", "NgayThangVanBan");
            DropColumn("dbo.Portal_DXSVDTXayDung", "HieuLuc");
            DropColumn("dbo.Portal_DXSVDTXayDung", "LoaiCongTrinh");
            DropColumn("dbo.Portal_DXSVDTXayDung", "NhomCongTrinh");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Portal_DXSVDTXayDung", "NhomCongTrinh", c => c.String());
            AddColumn("dbo.Portal_DXSVDTXayDung", "LoaiCongTrinh", c => c.String());
            AddColumn("dbo.Portal_DXSVDTXayDung", "HieuLuc", c => c.String());
            AddColumn("dbo.Portal_DXSVDTXayDung", "NgayThangVanBan", c => c.String());
            AddColumn("dbo.Portal_DXSVDTXayDung", "SoHieu", c => c.String());
            AddColumn("dbo.Portal_DXSVDTXayDung", "PhamVi", c => c.String());
            AddColumn("dbo.Portal_DXSVDTXayDung", "CoQuanCongBo", c => c.String());
            AddColumn("dbo.Portal_DXSVDTXayDung", "IDDeXuat", c => c.Int(nullable: false));
            AddColumn("dbo.Portal_DXSVDTBoPhan", "CongTrinh", c => c.String());
            AddColumn("dbo.Portal_DXSVDTBoPhan", "NhomCongTrinh", c => c.String());
            AddColumn("dbo.Portal_DXSVDTBoPhan", "LoaiCongTrinh", c => c.String());
            AddColumn("dbo.Portal_DXSVDTBoPhan", "HieuLuc", c => c.String());
            AddColumn("dbo.Portal_DXSVDTBoPhan", "NgayThangVanBan", c => c.String());
            AddColumn("dbo.Portal_DXSVDTBoPhan", "SoHieu", c => c.String());
            AddColumn("dbo.Portal_DXSVDTBoPhan", "PhamVi", c => c.String());
            AddColumn("dbo.Portal_DXSVDTBoPhan", "CoQuanCongBo", c => c.String());
            DropForeignKey("dbo.Portal_DXSVDTXayDung", "IdLoaiCongTrinh", "dbo.Portal_DXSVDTLoaiCongTrinh");
            DropForeignKey("dbo.Portal_DXSVDTLoaiCongTrinh", "IDDeXuat", "dbo.Portal_DXSuatVonDauTu");
            DropIndex("dbo.Portal_DXSVDTXayDung", new[] { "IdLoaiCongTrinh" });
            DropIndex("dbo.Portal_DXSVDTLoaiCongTrinh", new[] { "IDDeXuat" });
            AlterColumn("dbo.Portal_DXSVDTXayDung", "SuatVonDauTu", c => c.String());
            AlterColumn("dbo.Portal_DXSVDTBoPhan", "GiaBoPhanKetCau", c => c.String());
            DropColumn("dbo.Portal_DXSVDTXayDung", "GhiChu");
            DropColumn("dbo.Portal_DXSVDTXayDung", "IdLoaiCongTrinh");
            DropTable("dbo.Portal_DXSVDTLoaiCongTrinh");
            RenameIndex(table: "dbo.Portal_DXSVDTBoPhan", name: "IX_IdLoaiCongTrinh", newName: "IX_IDDeXuat");
            RenameColumn(table: "dbo.Portal_DXSVDTBoPhan", name: "IdLoaiCongTrinh", newName: "IDDeXuat");
            CreateIndex("dbo.Portal_DXSVDTXayDung", "IDDeXuat");
            AddForeignKey("dbo.Portal_DXSVDTXayDung", "IDDeXuat", "dbo.Portal_DXSuatVonDauTu", "Id", cascadeDelete: true);
        }
    }
}
