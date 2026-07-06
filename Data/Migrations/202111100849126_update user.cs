namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateuser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AppUsers", "PhamViDiaDiem", c => c.String());
            AddColumn("dbo.AppUsers", "IdLinhVucHoatDong", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AppUsers", "IdLinhVucHoatDong");
            DropColumn("dbo.AppUsers", "PhamViDiaDiem");
        }
    }
}
