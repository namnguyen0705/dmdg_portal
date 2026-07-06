namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditBangDeXuatNhanCong : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DXCongViecNhanCong", "Ten", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DXCongViecNhanCong", "Ten");
        }
    }
}
