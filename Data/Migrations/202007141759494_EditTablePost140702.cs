namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTablePost140702 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalPosts", "HienThi", c => c.Int());
            DropColumn("dbo.PortalPostCategories", "HienThi");
        }
        
        public override void Down()
        {
            AddColumn("dbo.PortalPostCategories", "HienThi", c => c.Int());
            DropColumn("dbo.PortalPosts", "HienThi");
        }
    }
}
