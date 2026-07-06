namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditUser2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "Token", c => c.String());
            AddColumn("dbo.AppUsers", "IsOnline", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsOnline");
            DropColumn("dbo.AppUsers", "Token");
        }
    }
}
