namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableDocumentCategory171102 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalDocumentCategories", "Alias", c => c.String(maxLength: 256, unicode: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalDocumentCategories", "Alias");
        }
    }
}
