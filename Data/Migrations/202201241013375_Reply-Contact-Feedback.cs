namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReplyContactFeedback : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContacts", "UserId", c => c.String());
            AddColumn("dbo.PortalContacts", "UserName", c => c.String());
            AddColumn("dbo.PortalContacts", "Content", c => c.String());
            AddColumn("dbo.PortalContacts", "ReplyDate", c => c.DateTime());
            AddColumn("dbo.PortalFeedbacks", "UserId", c => c.String());
            AddColumn("dbo.PortalFeedbacks", "UserName", c => c.String());
            AddColumn("dbo.PortalFeedbacks", "Content", c => c.String());
            AddColumn("dbo.PortalFeedbacks", "ReplyDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalFeedbacks", "ReplyDate");
            DropColumn("dbo.PortalFeedbacks", "Content");
            DropColumn("dbo.PortalFeedbacks", "UserName");
            DropColumn("dbo.PortalFeedbacks", "UserId");
            DropColumn("dbo.PortalContacts", "ReplyDate");
            DropColumn("dbo.PortalContacts", "Content");
            DropColumn("dbo.PortalContacts", "UserName");
            DropColumn("dbo.PortalContacts", "UserId");
        }
    }
}
