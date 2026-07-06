namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableAppUser211101 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "CreatedDate", c => c.DateTime());
            AddColumn("dbo.AppUsers", "CreatedBy", c => c.String(maxLength: 256));
            AddColumn("dbo.AppUsers", "UpdatedDate", c => c.DateTime());
            AddColumn("dbo.AppUsers", "UpdatedBy", c => c.String(maxLength: 256));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "UpdatedBy");
            DropColumn("dbo.AppUsers", "UpdatedDate");
            DropColumn("dbo.AppUsers", "CreatedBy");
            DropColumn("dbo.AppUsers", "CreatedDate");
        }
    }
}
