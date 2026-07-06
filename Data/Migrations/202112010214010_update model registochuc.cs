namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatemodelregistochuc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "ChucVuNguoiDaiDien", c => c.String());
            AddColumn("dbo.AppUsers", "HoTenNguoiQuanLy", c => c.String());
            AddColumn("dbo.AppUsers", "ChucVuNguoiQuanLy", c => c.String());
            AddColumn("dbo.AppUsers", "DonViPhongBan", c => c.String());
            AddColumn("dbo.AppUsers", "DienThoaiNguoiQuanLy", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "DienThoaiNguoiQuanLy");
            DropColumn("dbo.AppUsers", "DonViPhongBan");
            DropColumn("dbo.AppUsers", "ChucVuNguoiQuanLy");
            DropColumn("dbo.AppUsers", "HoTenNguoiQuanLy");
            DropColumn("dbo.AppUsers", "ChucVuNguoiDaiDien");
        }
    }
}
