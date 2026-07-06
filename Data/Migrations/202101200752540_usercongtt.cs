namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class usercongtt : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "ThoiHanTaiKhoan", c => c.Int());
            AddColumn("dbo.AppUsers", "IsTaiXuatFile", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsTaoBVDienDan", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsTaoBVDienDan");
            DropColumn("dbo.AppUsers", "IsTaiXuatFile");
            DropColumn("dbo.AppUsers", "ThoiHanTaiKhoan");
        }
    }
}
