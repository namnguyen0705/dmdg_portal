namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditTableAppUser251101 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "KhaiThacTuNgay", c => c.DateTime());
            AddColumn("dbo.AppUsers", "KhaiThacDenNgay", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "KhaiThacDenNgay");
            DropColumn("dbo.AppUsers", "KhaiThacTuNgay");
        }
    }
}
