namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class editGtt2411 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTs", "Order", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTs", "Order");
        }
    }
}
