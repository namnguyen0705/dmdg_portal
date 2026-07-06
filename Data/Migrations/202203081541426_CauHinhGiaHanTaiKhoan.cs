namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CauHinhGiaHanTaiKhoan : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "GiaHanTaiKhoan", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.CauHinhSites", "GiaHanTaiKhoan");
        }
    }
}
