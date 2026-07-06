namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditDXCVSuatVonDauTuBoPhan : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_DXSVDTBoPhan", "BoPhanKetCau", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_DXSVDTBoPhan", "BoPhanKetCau", c => c.Double());
        }
    }
}
