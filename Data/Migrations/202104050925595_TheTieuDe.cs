namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TheTieuDe : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "TheTieuDe", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.CauHinhSites", "TheTieuDe");
        }
    }
}
