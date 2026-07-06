namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addhangmuccongtrinh : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.HangMucCongTrinhs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdLoaiCongTrinh = c.Int(nullable: false),
                        TenHangMuc = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                        LoaiCongTrinh_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.LoaiCongTrinhs", t => t.LoaiCongTrinh_Id)
                .Index(t => t.LoaiCongTrinh_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.HangMucCongTrinhs", "LoaiCongTrinh_Id", "dbo.LoaiCongTrinhs");
            DropIndex("dbo.HangMucCongTrinhs", new[] { "LoaiCongTrinh_Id" });
            DropTable("dbo.HangMucCongTrinhs");
        }
    }
}
