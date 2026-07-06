namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableAppUser121001 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "Skype", c => c.String());
            AddColumn("dbo.AppUsers", "Facebook", c => c.String());
            AddColumn("dbo.AppUsers", "Twitter", c => c.String());
            AddColumn("dbo.AppUsers", "GioiThieu", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "GioiThieu");
            DropColumn("dbo.AppUsers", "Twitter");
            DropColumn("dbo.AppUsers", "Facebook");
            DropColumn("dbo.AppUsers", "Skype");
        }
    }
}
