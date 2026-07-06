namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatedbduancongtrinh : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DuAnCongTrinhs", "TenCongTrinh", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DuAnCongTrinhs", "TenCongTrinh");
        }
    }
}
