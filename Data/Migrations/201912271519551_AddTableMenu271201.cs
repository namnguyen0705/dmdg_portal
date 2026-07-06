namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableMenu271201 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalMenus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 256),
                        Description = c.String(maxLength: 500),
                        Controller = c.String(maxLength: 500),
                        Action = c.String(maxLength: 500),
                        TypeMenu = c.Int(nullable: false),
                        ParentId = c.Int(),
                        DisplayOrder = c.Int(),
                        Url = c.String(maxLength: 256),
                        IconCss = c.String(maxLength: 256),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalMenus", t => t.ParentId)
                .Index(t => t.ParentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalMenus", "ParentId", "dbo.PortalMenus");
            DropIndex("dbo.PortalMenus", new[] { "ParentId" });
            DropTable("dbo.PortalMenus");
        }
    }
}
