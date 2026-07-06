namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_Portal_FileDeXuat : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_FileDeXuat",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DuongDanFile = c.String(nullable: false, maxLength: 500),
                        TenFile = c.String(nullable: false, maxLength: 500),
                        IsExcel = c.Boolean(nullable: false),
                        DaImport = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Portal_FileDeXuat");
        }
    }
}
