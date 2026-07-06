namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditCauHinhSiteTB : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "ThongBaoXacThuc", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.CauHinhSites", "ThongBaoXacThuc");
        }
    }
}
