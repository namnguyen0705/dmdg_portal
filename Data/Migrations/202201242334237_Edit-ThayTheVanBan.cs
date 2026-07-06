namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditThayTheVanBan : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalDocumentThayThes", "IdLoaiThayThe", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalDocumentThayThes", "IdLoaiThayThe");
        }
    }
}
