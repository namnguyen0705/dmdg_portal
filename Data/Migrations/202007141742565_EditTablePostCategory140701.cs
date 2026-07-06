namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTablePostCategory140701 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalPostCategories", "HienThi", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalPostCategories", "HienThi");
        }
    }
}
