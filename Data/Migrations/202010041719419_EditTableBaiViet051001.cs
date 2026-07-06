namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableBaiViet051001 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanBaiViets", "FlagHome", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanBaiViets", "FlagHome");
        }
    }
}
