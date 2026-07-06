namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_congviec_dinhmuc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_CongViecVatLieu", "GiaChuaVAT", c => c.Double(nullable: false));
            AddColumn("dbo.Portal_CongViecVatLieu", "GiaVAT", c => c.Double(nullable: false));
            DropColumn("dbo.Portal_CongViecVatLieu", "Gia");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Portal_CongViecVatLieu", "Gia", c => c.Double(nullable: false));
            DropColumn("dbo.Portal_CongViecVatLieu", "GiaVAT");
            DropColumn("dbo.Portal_CongViecVatLieu", "GiaChuaVAT");
        }
    }
}
