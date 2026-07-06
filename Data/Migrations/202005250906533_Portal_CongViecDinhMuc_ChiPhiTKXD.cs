namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Portal_CongViecDinhMuc_ChiPhiTKXD : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "ChiPhiXayDung1", c => c.Double());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_CongViecDinhMuc_ChiPhiTKXD", "ChiPhiXayDung1");
        }
    }
}
