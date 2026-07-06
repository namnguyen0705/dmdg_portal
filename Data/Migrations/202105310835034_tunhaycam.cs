namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tunhaycam : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TuNhayCams",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.TuNhayCams");
        }
    }
}
