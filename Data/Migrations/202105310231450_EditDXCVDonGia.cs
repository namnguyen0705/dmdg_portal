namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditDXCVDonGia : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Portal_DXCVDonGia", "CreatedDate");
            DropColumn("dbo.Portal_DXCVDonGia", "CreatedBy");
            DropColumn("dbo.Portal_DXCVDonGia", "UpdatedDate");
            DropColumn("dbo.Portal_DXCVDonGia", "UpdatedBy");
            DropColumn("dbo.Portal_DXCVDonGia", "MetaKeyword");
            DropColumn("dbo.Portal_DXCVDonGia", "MetaDescription");
            DropColumn("dbo.Portal_DXCVDonGia", "Status");
            DropColumn("dbo.Portal_DXCVDonGia", "Delete");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Portal_DXCVDonGia", "Delete", c => c.Boolean(nullable: false));
            AddColumn("dbo.Portal_DXCVDonGia", "Status", c => c.Boolean(nullable: false));
            AddColumn("dbo.Portal_DXCVDonGia", "MetaDescription", c => c.String(maxLength: 256));
            AddColumn("dbo.Portal_DXCVDonGia", "MetaKeyword", c => c.String(maxLength: 256));
            AddColumn("dbo.Portal_DXCVDonGia", "UpdatedBy", c => c.String(maxLength: 256));
            AddColumn("dbo.Portal_DXCVDonGia", "UpdatedDate", c => c.DateTime());
            AddColumn("dbo.Portal_DXCVDonGia", "CreatedBy", c => c.String(maxLength: 256));
            AddColumn("dbo.Portal_DXCVDonGia", "CreatedDate", c => c.DateTime());
        }
    }
}
