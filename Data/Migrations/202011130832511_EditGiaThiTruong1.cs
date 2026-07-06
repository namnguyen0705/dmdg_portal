namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditGiaThiTruong1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTs", "DonViBaoGia", c => c.String());
            AddColumn("dbo.PortalGTTs", "NgayBanHanh", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTs", "NgayBanHanh");
            DropColumn("dbo.PortalGTTs", "DonViBaoGia");
        }
    }
}
