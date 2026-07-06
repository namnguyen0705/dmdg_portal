namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class deexuattheomaumoi1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_DXCongViecVatLieu", "GhiChu", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_DXCongViecVatLieu", "GhiChu", c => c.Double());
        }
    }
}
