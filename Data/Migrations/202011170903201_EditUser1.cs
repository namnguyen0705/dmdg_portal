namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditUser1 : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.AppUsers", "Token");
            DropColumn("dbo.AppUsers", "IsOnline");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AppUsers", "IsOnline", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "Token", c => c.String());
        }
    }
}
