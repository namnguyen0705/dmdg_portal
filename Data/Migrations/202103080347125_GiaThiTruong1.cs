namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GiaThiTruong1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalGTTs", "ToChucBaoGia", c => c.String(maxLength: 256));
            AddColumn("dbo.PortalGTTTiepNhans", "ToChucBaoGia", c => c.String(maxLength: 256));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTTiepNhans", "ToChucBaoGia");
            DropColumn("dbo.PortalGTTs", "ToChucBaoGia");
        }
    }
}
