namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditCongTrinh : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DuAnCongTrinhChiPhis", "GiaTriLapDatTruocThue", c => c.Double());
            AddColumn("dbo.DuAnCongTrinhChiPhis", "ThueLapDatGTGT", c => c.Double());
            AddColumn("dbo.DuAnCongTrinhChiPhis", "GiaTriLapDatSauThue", c => c.Double());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DuAnCongTrinhChiPhis", "GiaTriLapDatSauThue");
            DropColumn("dbo.DuAnCongTrinhChiPhis", "ThueLapDatGTGT");
            DropColumn("dbo.DuAnCongTrinhChiPhis", "GiaTriLapDatTruocThue");
        }
    }
}
