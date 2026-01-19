namespace Repository_CodeFirst.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddContentViewCount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Contents", "ViewCount", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Contents", "ViewCount");
        }
    }
}
