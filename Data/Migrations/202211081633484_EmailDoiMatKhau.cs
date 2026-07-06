namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EmailDoiMatKhau : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "EmailDoiMatKhau", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.CauHinhSites", "EmailDoiMatKhau");
        }
    }
}
