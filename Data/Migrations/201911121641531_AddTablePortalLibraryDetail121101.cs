namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTablePortalLibraryDetail121101 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalLibraryDetails",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdLibrary = c.Int(nullable: false),
                        Path = c.String(),
                        Caption = c.String(),
                        ThumbnailImage = c.String(),
                        DisplayOrder = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PortalLibraries", t => t.IdLibrary, cascadeDelete: true)
                .Index(t => t.IdLibrary);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PortalLibraryDetails", "IdLibrary", "dbo.PortalLibraries");
            DropIndex("dbo.PortalLibraryDetails", new[] { "IdLibrary" });
            DropTable("dbo.PortalLibraryDetails");
        }
    }
}
