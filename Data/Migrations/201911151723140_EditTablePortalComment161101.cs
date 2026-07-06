namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTablePortalComment161101 : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.PortalComments", "IdPost");
            AddForeignKey("dbo.PortalComments", "IdPost", "dbo.PortalPosts", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalComments", "IdPost", "dbo.PortalPosts");
            DropIndex("dbo.PortalComments", new[] { "IdPost" });
        }
    }
}
