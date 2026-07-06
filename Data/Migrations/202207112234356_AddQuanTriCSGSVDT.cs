namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddQuanTriCSGSVDT : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "IsQuanTriChiSoGia", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "IsQuanTriSuatVonDauTu", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsQuanTriSuatVonDauTu");
            DropColumn("dbo.AppUsers", "IsQuanTriChiSoGia");
        }
    }
}
