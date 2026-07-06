namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableDienDan270901 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DienDanBaiViets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdChuDe = c.Int(nullable: false),
                        Ten = c.String(),
                        Alias = c.String(),
                        MoTa = c.String(),
                        NoiDung = c.String(),
                        View = c.Int(nullable: false),
                        SoBinhLuan = c.Int(nullable: false),
                        TapTinDinhKem = c.String(),
                        Ghim = c.Boolean(nullable: false),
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
                "dbo.DienDanBinhLuans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdBaiViet = c.Int(nullable: false),
                        NoiDung = c.String(),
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
                "dbo.DienDanChuDes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdNhomChuDe = c.Int(nullable: false),
                        Ten = c.String(),
                        Alias = c.String(),
                        Icon = c.String(),
                        SoChuDe = c.Int(nullable: false),
                        SoBaiViet = c.Int(nullable: false),
                        MoTa = c.String(),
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
                "dbo.DienDanNhomChuDes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(),
                        MoTa = c.String(),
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
            DropTable("dbo.DienDanNhomChuDes");
            DropTable("dbo.DienDanChuDes");
            DropTable("dbo.DienDanBinhLuans");
            DropTable("dbo.DienDanBaiViets");
        }
    }
}
