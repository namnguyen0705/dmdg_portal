namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_de_xuat_fix_Self_referencing_loop : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Portal_CongViecDonGia", "IdDeXuat", "dbo.Portal_DeXuatDonGia");
            DropIndex("dbo.Portal_CongViecDonGia", new[] { "IdDeXuat" });
            AddColumn("dbo.Portal_CongViecDonGia", "Portal_DeXuatDonGia_Id", c => c.Int());
            CreateIndex("dbo.Portal_CongViecDonGia", "Portal_DeXuatDonGia_Id");
            AddForeignKey("dbo.Portal_CongViecDonGia", "Portal_DeXuatDonGia_Id", "dbo.Portal_DeXuatDonGia", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Portal_CongViecDonGia", "Portal_DeXuatDonGia_Id", "dbo.Portal_DeXuatDonGia");
            DropIndex("dbo.Portal_CongViecDonGia", new[] { "Portal_DeXuatDonGia_Id" });
            DropColumn("dbo.Portal_CongViecDonGia", "Portal_DeXuatDonGia_Id");
            CreateIndex("dbo.Portal_CongViecDonGia", "IdDeXuat");
            AddForeignKey("dbo.Portal_CongViecDonGia", "IdDeXuat", "dbo.Portal_DeXuatDonGia", "Id", cascadeDelete: true);
        }
    }
}
