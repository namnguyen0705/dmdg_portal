namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FileDuAn : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.FileDuAns",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DuongDanFile = c.String(nullable: false, maxLength: 500),
                        TenFile = c.String(nullable: false, maxLength: 500),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.DuAnCongTrinhs", "DuongDanFile", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DuAnCongTrinhs", "DuongDanFile");
            DropTable("dbo.FileDuAns");
        }
    }
}
