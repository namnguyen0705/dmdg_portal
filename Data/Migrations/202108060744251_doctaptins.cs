namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class doctaptins : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalDocumentTapTin",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdDocument = c.Int(nullable: false),
                        IdTapTin = c.Int(nullable: false),
                        IdFolder = c.Int(nullable: false),
                        Name = c.String(),
                        FilePath = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.PortalDocumentTapTin");
        }
    }
}
