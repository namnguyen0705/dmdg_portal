namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class editNhomChuDe : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DienDanNhomChuDes", "NhomQuanTri", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DienDanNhomChuDes", "NhomQuanTri");
        }
    }
}
