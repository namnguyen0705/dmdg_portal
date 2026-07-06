namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDeXuatBoPhan : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_DXSVDTBoPhan", "IdLoaiCongTrinh", "dbo.Portal_DXSuatVonDauTu");
            AddForeignKey("dbo.Portal_DXSVDTBoPhan", "IdLoaiCongTrinh", "dbo.Portal_DXSVDTLoaiCongTrinh", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_DXSVDTBoPhan", "IdLoaiCongTrinh", "dbo.Portal_DXSVDTLoaiCongTrinh");
            AddForeignKey("dbo.Portal_DXSVDTBoPhan", "IdLoaiCongTrinh", "dbo.Portal_DXSuatVonDauTu", "Id", cascadeDelete: true);
        }
    }
}
