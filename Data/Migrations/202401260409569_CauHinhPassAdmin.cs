namespace Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class CauHinhPassAdmin : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CauHinhSites", "AdminPass", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.CauHinhSites", "AdminPass");
        }
    }
}
