namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateemailnguoidaidien : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "EmailNguoiDaiDien", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "EmailNguoiDaiDien");
        }
    }
}
