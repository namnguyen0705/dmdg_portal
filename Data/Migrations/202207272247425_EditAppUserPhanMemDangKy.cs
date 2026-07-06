namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditAppUserPhanMemDangKy : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUserPhanMems", "RegiterFromWeb", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUserPhanMems", "RegiterFromWeb");
        }
    }
}
