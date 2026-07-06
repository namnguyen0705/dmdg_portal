namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_Portal_DeXuatDinhMuc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portal_DinhMuc", "DaImportFile", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portal_DinhMuc", "DaImportFile");
        }
    }
}
