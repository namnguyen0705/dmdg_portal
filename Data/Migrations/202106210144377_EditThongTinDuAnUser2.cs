namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditThongTinDuAnUser2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "IsHopDong", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsHopDong");
        }
    }
}
