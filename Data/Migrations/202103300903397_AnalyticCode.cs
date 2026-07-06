namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AnalyticCode : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "AnalyticCode", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.CauHinhSites", "AnalyticCode");
        }
    }
}
