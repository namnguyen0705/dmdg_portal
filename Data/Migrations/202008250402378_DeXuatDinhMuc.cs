namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeXuatDinhMuc : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_DinhMuc", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs");
            DropIndex("dbo.Portal_DinhMuc", new[] { "IdCoQuanBanHanh" });
            AddColumn("dbo.Portal_DinhMuc", "HieuLuc", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DinhMuc", "HieuLuc");
            CreateIndex("dbo.Portal_DinhMuc", "IdCoQuanBanHanh");
            AddForeignKey("dbo.Portal_DinhMuc", "IdCoQuanBanHanh", "dbo.PortalCoQuanBanHanhs", "Id", cascadeDelete: true);
        }
    }
}
