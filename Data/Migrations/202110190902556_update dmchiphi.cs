namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatedmchiphi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.VanBanThayTheDinhMucChiPhis", "LoaiDinhMuc", c => c.Int());
            AddColumn("dbo.VanBanThayTheDinhMucChiPhis", "LoaiThayThe", c => c.Int());
            DropColumn("dbo.VanBanThayTheDinhMucChiPhis", "Loai");
        }
        
        public override void Down()
        {
            AddColumn("dbo.VanBanThayTheDinhMucChiPhis", "Loai", c => c.Int(nullable: false));
            DropColumn("dbo.VanBanThayTheDinhMucChiPhis", "LoaiThayThe");
            DropColumn("dbo.VanBanThayTheDinhMucChiPhis", "LoaiDinhMuc");
        }
    }
}
