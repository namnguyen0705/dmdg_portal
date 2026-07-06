namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updavatar : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTTiepNhans", "Avatar", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTTiepNhans", "Avatar");
        }
    }
}
