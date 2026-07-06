namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatecontactdb : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PortalContactDetails", "DieuKhoanDangKy", c => c.String());
            DropTable("dbo.CauHinhSites");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.CauHinhSites",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmailKichHoat = c.String(),
                        EmailKichHoatThanhCong = c.String(),
                        EmailNhanTin = c.String(),
                        SizeFileUpload = c.String(),
                        EmailHeThong = c.String(),
                        PasswordEmail = c.String(),
                        CreatedDate = c.DateTime(),
                        CreatedBy = c.String(maxLength: 256),
                        UpdatedDate = c.DateTime(),
                        UpdatedBy = c.String(maxLength: 256),
                        MetaKeyword = c.String(maxLength: 256),
                        MetaDescription = c.String(maxLength: 256),
                        Status = c.Boolean(nullable: false),
                        Delete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            DropColumn("dbo.PortalContactDetails", "DieuKhoanDangKy");
        }
    }
}
