namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class filemau : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.FileMauDeXuat",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdMenu = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.FileMauDeXuat");
        }
    }
}
