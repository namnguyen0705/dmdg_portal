namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EdiTableDinhMuc011201 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Dm_DinhMuc", "IDTinh", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Dm_DinhMuc", "IDTinh");
        }
    }
}
