namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DMDGBGThayThe : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bg_BangGiaThayThe",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdBangGia = c.Int(nullable: false),
                        IdBangGiaThayThe = c.Int(nullable: false),
                        IdLoaiThayThe = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Dg_DonGiaThayThe",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdDonGia = c.Int(nullable: false),
                        IdDonGiaThayThe = c.Int(nullable: false),
                        IdLoaiThayThe = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Dm_DinhMucThayThe",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdDinhMuc = c.Int(nullable: false),
                        IdDinhMucThayThe = c.Int(nullable: false),
                        IdLoaiThayThe = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Dm_DinhMucThayThe");
            DropTable("dbo.Dg_DonGiaThayThe");
            DropTable("dbo.Bg_BangGiaThayThe");
        }
    }
}
