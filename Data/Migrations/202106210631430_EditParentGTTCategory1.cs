namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditParentGTTCategory1 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.PortalGTTCategories", "ParentId", "dbo.PortalGTTCategories");
            DropIndex("dbo.PortalGTTCategories", new[] { "ParentId" });
        }
        
        public override void Down()
        {
            CreateIndex("dbo.PortalGTTCategories", "ParentId");
            AddForeignKey("dbo.PortalGTTCategories", "ParentId", "dbo.PortalGTTCategories", "Id");
        }
    }
}
