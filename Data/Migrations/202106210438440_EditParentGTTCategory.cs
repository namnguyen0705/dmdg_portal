namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditParentGTTCategory : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.PortalPosts", "PortalGTTCategory_Id", "dbo.PortalGTTCategories");
            DropIndex("dbo.PortalPosts", new[] { "PortalGTTCategory_Id" });
            DropColumn("dbo.PortalPosts", "PortalGTTCategory_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.PortalPosts", "PortalGTTCategory_Id", c => c.Int());
            CreateIndex("dbo.PortalPosts", "PortalGTTCategory_Id");
            AddForeignKey("dbo.PortalPosts", "PortalGTTCategory_Id", "dbo.PortalGTTCategories", "Id");
        }
    }
}
