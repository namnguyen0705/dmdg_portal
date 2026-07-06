namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatedbcontactdetailimg : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "facebookImg", c => c.String());
            AddColumn("dbo.PortalContactDetails", "twitterImg", c => c.String());
            AddColumn("dbo.PortalContactDetails", "googleImg", c => c.String());
            AddColumn("dbo.PortalContactDetails", "instagramImg", c => c.String());
            AddColumn("dbo.PortalContactDetails", "youtubeImg", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalContactDetails", "youtubeImg");
            DropColumn("dbo.PortalContactDetails", "instagramImg");
            DropColumn("dbo.PortalContactDetails", "googleImg");
            DropColumn("dbo.PortalContactDetails", "twitterImg");
            DropColumn("dbo.PortalContactDetails", "facebookImg");
        }
    }
}
