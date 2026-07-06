namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class appUserexcel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "IsExcel", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsExcel");
        }
    }
}
