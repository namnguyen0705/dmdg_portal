namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_Portal_DinhMuc_column_DuongDanFile : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Portal_DinhMuc", "DuongDanFile", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Portal_DinhMuc", "DuongDanFile", c => c.String(maxLength: 256));
        }
    }
}
