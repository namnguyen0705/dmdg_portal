namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableDocumentCategory171101 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalDocumentCategories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Description = c.String(),
                        DisplayOrder = c.Int(),
                        Note = c.String(),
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
            
            AddColumn("dbo.PortalDocuments", "IdCategory", c => c.Int());
            AddColumn("dbo.PortalDocuments", "DateIssued", c => c.DateTime());
            CreateIndex("dbo.PortalDocuments", "IdCategory");
            AddForeignKey("dbo.PortalDocuments", "IdCategory", "dbo.PortalDocumentCategories", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalDocuments", "IdCategory", "dbo.PortalDocumentCategories");
            DropIndex("dbo.PortalDocuments", new[] { "IdCategory" });
            DropColumn("dbo.PortalDocuments", "DateIssued");
            DropColumn("dbo.PortalDocuments", "IdCategory");
            DropTable("dbo.PortalDocumentCategories");
        }
    }
}
