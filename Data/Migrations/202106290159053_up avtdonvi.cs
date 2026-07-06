namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class upavtdonvi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTs", "AvatarDonVi", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTs", "AvatarDonVi");
        }
    }
}
