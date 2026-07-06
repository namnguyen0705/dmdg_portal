namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatevanbanthaythe : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PortalDocumentThayThes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdVanBan = c.Int(nullable: false),
                        IdVanBanThayThe = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.VanBanThayTheDinhMucChiPhis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Loai = c.Int(nullable: false),
                        IdDinhMuc = c.Int(nullable: false),
                        IdThayThe = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.VanBanThayTheDinhMucs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdDinhMuc = c.Int(nullable: false),
                        IdThayThe = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.VanBanThayTheDonGias",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdDonGia = c.Int(nullable: false),
                        IdThayThe = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.VanBanThayTheDonGias");
            DropTable("dbo.VanBanThayTheDinhMucs");
            DropTable("dbo.VanBanThayTheDinhMucChiPhis");
            DropTable("dbo.PortalDocumentThayThes");
        }
    }
}
