namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditCauHinhSite : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "SmtpHost", c => c.String());
            AddColumn("dbo.CauHinhSites", "SmtpPort", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.CauHinhSites", "SmtpPort");
            DropColumn("dbo.CauHinhSites", "SmtpHost");
        }
    }
}
