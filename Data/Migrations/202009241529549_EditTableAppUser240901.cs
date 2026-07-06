namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableAppUser240901 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "AnhCmndMatTruoc", c => c.String());
            AddColumn("dbo.AppUsers", "AnhCmndMatSau", c => c.String());
            AddColumn("dbo.AppUsers", "TapTinDinhKem", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "TapTinDinhKem");
            DropColumn("dbo.AppUsers", "AnhCmndMatSau");
            DropColumn("dbo.AppUsers", "AnhCmndMatTruoc");
        }
    }
}
