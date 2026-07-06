namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatecongviecvatlieu : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_CongViecVatLieu", "GiaChuaVAT", c => c.Double());
            AlterColumn("dbo.Portal_CongViecVatLieu", "GiaVAT", c => c.Double());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_CongViecVatLieu", "GiaVAT", c => c.Double(nullable: false));
            AlterColumn("dbo.Portal_CongViecVatLieu", "GiaChuaVAT", c => c.Double(nullable: false));
        }
    }
}
