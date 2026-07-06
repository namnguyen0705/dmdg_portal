namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dnbaogiaPortal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "IsDoanhNghiepBG", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IsDoanhNghiepBG");
        }
    }
}
