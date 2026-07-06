namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QuyenQuantriChoUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "IsQuanTriDinhMuc", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsQuanTriDonGia", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsQuanTriGia", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsQuanTriHopDong", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsQuanTriHopDong");
            DropColumn("dbo.AppUsers", "IsQuanTriGia");
            DropColumn("dbo.AppUsers", "IsQuanTriDonGia");
            DropColumn("dbo.AppUsers", "IsQuanTriDinhMuc");
        }
    }
}
