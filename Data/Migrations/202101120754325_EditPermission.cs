namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditPermission : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Permissions", "CanPublic", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Permissions", "CanPublic");
        }
    }
}
