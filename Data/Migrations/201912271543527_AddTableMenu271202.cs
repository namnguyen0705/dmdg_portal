namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableMenu271202 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalMenus", "IsMenuChinh", c => c.Boolean(nullable: false));
            AddColumn("dbo.PortalMenus", "IsMenuTraCuu", c => c.Boolean(nullable: false));
            DropColumn("dbo.PortalMenus", "TypeMenu");
        }
        
        public override void Down()
        {
            AddColumn("dbo.PortalMenus", "TypeMenu", c => c.Int(nullable: false));
            DropColumn("dbo.PortalMenus", "IsMenuTraCuu");
            DropColumn("dbo.PortalMenus", "IsMenuChinh");
        }
    }
}
