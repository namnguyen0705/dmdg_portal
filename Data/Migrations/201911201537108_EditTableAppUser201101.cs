namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableAppUser201101 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalComments", "IdLibrary", c => c.Int());
            AddColumn("dbo.AppUsers", "IsSystem", c => c.Boolean(nullable: false));
            DropColumn("dbo.AppUsers", "OnlineTime");
            DropColumn("dbo.AppUsers", "Online");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AppUsers", "Online", c => c.Boolean(nullable: false));
            AddColumn("dbo.AppUsers", "OnlineTime", c => c.DateTime());
            DropColumn("dbo.AppUsers", "IsSystem");
            DropColumn("dbo.PortalComments", "IdLibrary");
        }
    }
}
