namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDocument181101 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalDocuments", "Code", c => c.String());
            AddColumn("dbo.PortalDocuments", "Signer", c => c.String());
            AddColumn("dbo.PortalDocuments", "AgencyIssued", c => c.String());
            AddColumn("dbo.PortalDocuments", "EffectiveDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalDocuments", "EffectiveDate");
            DropColumn("dbo.PortalDocuments", "AgencyIssued");
            DropColumn("dbo.PortalDocuments", "Signer");
            DropColumn("dbo.PortalDocuments", "Code");
        }
    }
}
