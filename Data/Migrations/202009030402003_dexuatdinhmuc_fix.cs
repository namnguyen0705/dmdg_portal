namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dexuatdinhmuc_fix : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_DinhMuc", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc");
            DropIndex("dbo.Portal_DinhMuc", new[] { "IdHieuLucDinhMuc" });
        }
        
        public override void Down()
        {
            CreateIndex("dbo.Portal_DinhMuc", "IdHieuLucDinhMuc");
            AddForeignKey("dbo.Portal_DinhMuc", "IdHieuLucDinhMuc", "dbo.Portal_DanhMucHieuLucDinhMuc", "Id", cascadeDelete: true);
        }
    }
}
