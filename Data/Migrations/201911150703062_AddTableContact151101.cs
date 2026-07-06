namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableContact151101 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalContacts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 250),
                        Email = c.String(maxLength: 250),
                        Phone = c.String(maxLength: 128),
                        Subject = c.String(),
                        Message = c.String(),
                        CreatedDate = c.DateTime(nullable: false),
                        Status = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.PortalFeedbacks", "FilePath", c => c.String());
            AlterColumn("dbo.PortalFeedbacks", "Subject", c => c.String());
            AlterColumn("dbo.PortalFeedbacks", "Message", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.PortalFeedbacks", "Message", c => c.String(maxLength: 500));
            AlterColumn("dbo.PortalFeedbacks", "Subject", c => c.String(maxLength: 250));
            DropColumn("dbo.PortalFeedbacks", "FilePath");
            DropTable("dbo.PortalContacts");
        }
    }
}
