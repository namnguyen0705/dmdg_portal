namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateduancongtrinh : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DuAnCongTrinhs", "IdCongTrinh", c => c.Int());
            AddColumn("dbo.DuAnCongTrinhs", "GhiChu", c => c.String());
            AddColumn("dbo.DuAnCongTrinhs", "IdTinh", c => c.Int());
            AlterColumn("dbo.DuAnCongTrinhs", "ThoiDiemXayDung", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DuAnCongTrinhs", "ThoiDiemXayDung", c => c.Int());
            DropColumn("dbo.DuAnCongTrinhs", "IdTinh");
            DropColumn("dbo.DuAnCongTrinhs", "GhiChu");
            DropColumn("dbo.DuAnCongTrinhs", "IdCongTrinh");
        }
    }
}
