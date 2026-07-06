namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditFileMauDeXuat : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.FileMauDeXuat", "Ma", c => c.String());
            AddColumn("dbo.FileMauDeXuat", "Ten", c => c.String());
            DropColumn("dbo.FileMauDeXuat", "IdMenu");
        }
        
        public override void Down()
        {
            AddColumn("dbo.FileMauDeXuat", "IdMenu", c => c.Int(nullable: false));
            DropColumn("dbo.FileMauDeXuat", "Ten");
            DropColumn("dbo.FileMauDeXuat", "Ma");
        }
    }
}
