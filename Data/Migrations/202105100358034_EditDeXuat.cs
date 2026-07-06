namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditDeXuat : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DinhMuc", "TenCoQuanBanHanh", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DinhMuc", "TenCoQuanBanHanh");
        }
    }
}
