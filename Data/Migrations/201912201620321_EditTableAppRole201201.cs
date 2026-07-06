namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableAppRole201201 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppRoles", "GhiChu", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppRoles", "GhiChu");
        }
    }
}
