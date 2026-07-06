namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NguoiDaiDien : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "NguoiDaiDien", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "NguoiDaiDien");
        }
    }
}
