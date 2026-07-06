namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditDanhMucKhuVuc : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DanhMucKhuVucs",
                c => new
                    {
                        IDDanhMucKhuVuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.IDDanhMucKhuVuc);
            
            AddColumn("dbo.Dc_dmTinh", "IsTinh", c => c.Int(nullable: false));
            AddColumn("dbo.Dc_dmTinh", "IdDanhMucKhuVuc", c => c.Int());
            AddColumn("dbo.PortalGTTs", "ThoiDiemBaoGia", c => c.DateTime());
            AddColumn("dbo.PortalGTTs", "ThoiHanBaoGia", c => c.DateTime());
            AddColumn("dbo.PortalGTTs", "IdCoQuanBanHanh", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.PortalGTTs", "IdCoQuanBanHanh");
            DropColumn("dbo.PortalGTTs", "ThoiHanBaoGia");
            DropColumn("dbo.PortalGTTs", "ThoiDiemBaoGia");
            DropColumn("dbo.Dc_dmTinh", "IdDanhMucKhuVuc");
            DropColumn("dbo.Dc_dmTinh", "IsTinh");
            DropTable("dbo.DanhMucKhuVucs");
        }
    }
}
