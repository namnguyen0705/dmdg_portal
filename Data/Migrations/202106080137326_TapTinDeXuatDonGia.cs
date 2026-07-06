namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TapTinDeXuatDonGia : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Portal_DXDonGiaTapTins",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IDDonGia = c.Int(nullable: false),
                        TapTin = c.String(),
                        TenTapTin = c.String(),
                        DungLuongTapTin = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Portal_DXDonGiaTapTins");
        }
    }
}
