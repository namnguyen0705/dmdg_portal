namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableAppUser241101 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "IsToChucCaNhan", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "SoChungMinhThu", c => c.String());
            AddColumn("dbo.AppUsers", "NgayCap", c => c.DateTime());
            AddColumn("dbo.AppUsers", "NoiCap", c => c.String());
            AddColumn("dbo.AppUsers", "Fax", c => c.String());
            AddColumn("dbo.AppUsers", "DanhMucNoiDung", c => c.String());
            AddColumn("dbo.AppUsers", "IsNhanThongTinSoLieu", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsKhaiThacQuaInternet", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsNhanTrucTiep", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsNhanQuaCongVan", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsNhanQuaBuiDien", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsNhanQuaFax", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsNhanQuaEmail", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsNhanQuaEmail");
            DropColumn("dbo.AppUsers", "IsNhanQuaFax");
            DropColumn("dbo.AppUsers", "IsNhanQuaBuiDien");
            DropColumn("dbo.AppUsers", "IsNhanQuaCongVan");
            DropColumn("dbo.AppUsers", "IsNhanTrucTiep");
            DropColumn("dbo.AppUsers", "IsKhaiThacQuaInternet");
            DropColumn("dbo.AppUsers", "IsNhanThongTinSoLieu");
            DropColumn("dbo.AppUsers", "DanhMucNoiDung");
            DropColumn("dbo.AppUsers", "Fax");
            DropColumn("dbo.AppUsers", "NoiCap");
            DropColumn("dbo.AppUsers", "NgayCap");
            DropColumn("dbo.AppUsers", "SoChungMinhThu");
            DropColumn("dbo.AppUsers", "IsToChucCaNhan");
        }
    }
}
