namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class appuserblocked : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "isBlocked", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "isBlocked");
        }
    }
}
