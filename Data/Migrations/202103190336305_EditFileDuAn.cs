namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EditFileDuAn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.FileDuAns", "DuAnCongTrinh_IdDuAn", c => c.Int());
            CreateIndex("dbo.FileDuAns", "DuAnCongTrinh_IdDuAn");
            AddForeignKey("dbo.FileDuAns", "DuAnCongTrinh_IdDuAn", "dbo.DuAnCongTrinhs", "IdDuAn");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.FileDuAns", "DuAnCongTrinh_IdDuAn", "dbo.DuAnCongTrinhs");
            DropIndex("dbo.FileDuAns", new[] { "DuAnCongTrinh_IdDuAn" });
            DropColumn("dbo.FileDuAns", "DuAnCongTrinh_IdDuAn");
        }
    }
}
