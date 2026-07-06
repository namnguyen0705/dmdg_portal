namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableLibrary011101 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalLibraries",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(maxLength: 128),
                        Type = c.Int(nullable: false),
                        Url = c.String(maxLength: 256),
                        Description = c.String(),
                        HomeFlag = c.Boolean(nullable: false),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.PortalLinkWebs", "TypeLink", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalLinkWebs", "TypeLink");
            DropTable("dbo.PortalLibraries");
        }
    }
}
