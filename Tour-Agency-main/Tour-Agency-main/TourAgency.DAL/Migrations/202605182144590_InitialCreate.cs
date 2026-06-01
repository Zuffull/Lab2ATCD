namespace TourAgency.DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Userid = c.Int(nullable: false),
                        Tourid = c.Int(nullable: false),
                        Bookingdate = c.DateTime(nullable: false),
                        Status = c.String(nullable: false, maxLength: 50),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Startdate = c.Int(nullable: false),
                        Enddate = c.Int(nullable: false),
                        Guest = c.Int(nullable: false),
                        Transport = c.String(nullable: false, maxLength: 50),
                        Namehotel = c.String(nullable: false, maxLength: 200),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tours", t => t.Tourid, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.Userid, cascadeDelete: true)
                .Index(t => t.Userid)
                .Index(t => t.Tourid);
            
            CreateTable(
                "dbo.Tours",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 150),
                        Description = c.String(),
                        Price = c.String(nullable: false),
                        Country = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Region = c.String(nullable: false),
                        Days = c.Int(nullable: false),
                        Rating = c.Double(nullable: false),
                        Avplace = c.Int(nullable: false),
                        Hot = c.Boolean(nullable: false),
                        TourType = c.String(nullable: false),
                        ImageUrl = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false, maxLength: 100),
                        PasswordHh = c.String(nullable: false),
                        Role = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Bookings", "Userid", "dbo.Users");
            DropForeignKey("dbo.Bookings", "Tourid", "dbo.Tours");
            DropIndex("dbo.Bookings", new[] { "Tourid" });
            DropIndex("dbo.Bookings", new[] { "Userid" });
            DropTable("dbo.Users");
            DropTable("dbo.Tours");
            DropTable("dbo.Bookings");
        }
    }
}
