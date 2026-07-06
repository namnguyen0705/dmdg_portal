namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditDeXuatPath : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DinhMuc", "DuongDanFileEx", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DinhMuc", "DuongDanFileEx");
        }
    }
}
