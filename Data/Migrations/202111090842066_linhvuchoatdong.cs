namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class linhvuchoatdong : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LinhVucHoatDongs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        ParentId = c.Int(),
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
            
        }
        
        public override void Down()
        {
            DropTable("dbo.LinhVucHoatDongs");
        }
    }
}
