namespace TourAgency.DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTourFields : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Bookings", new[] { "Userid" });
            DropIndex("dbo.Bookings", new[] { "Tourid" });
            CreateTable(
                "dbo.TransportHotelBookings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        TourId = c.Int(),
                        BookingType = c.Int(nullable: false),
                        ProviderName = c.String(nullable: false, maxLength: 120),
                        TransportType = c.String(maxLength: 120),
                        RouteFrom = c.String(maxLength: 120),
                        RouteTo = c.String(maxLength: 120),
                        HotelName = c.String(maxLength: 160),
                        RoomType = c.String(maxLength: 80),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tours", t => t.TourId)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.TourId);
            
            AddColumn("dbo.Bookings", "PeopleCount", c => c.Int(nullable: false));
            AddColumn("dbo.Bookings", "TotalPrice", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Bookings", "CreatedAt", c => c.DateTime(nullable: false));
            AddColumn("dbo.Bookings", "Comment", c => c.String(maxLength: 1000));
            AddColumn("dbo.Tours", "Type", c => c.String(nullable: false, maxLength: 60));
            AddColumn("dbo.Tours", "IsHot", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tours", "StartDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tours", "EndDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tours", "AvailableSeats", c => c.Int(nullable: false));
            AddColumn("dbo.Tours", "TransportType", c => c.String(maxLength: 120));
            AddColumn("dbo.Tours", "HotelName", c => c.String(maxLength: 160));
            AddColumn("dbo.Tours", "CreatedAt", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tours", "UpdatedAt", c => c.DateTime(nullable: false));
            AddColumn("dbo.Users", "FullName", c => c.String(nullable: false, maxLength: 80));
            AlterColumn("dbo.Bookings", "Status", c => c.Int(nullable: false));
            AlterColumn("dbo.Tours", "Title", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tours", "Description", c => c.String(maxLength: 2000));
            AlterColumn("dbo.Tours", "Price", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tours", "Country", c => c.String(nullable: false, maxLength: 80));
            AlterColumn("dbo.Tours", "Region", c => c.String(maxLength: 80));
            AlterColumn("dbo.Tours", "ImageUrl", c => c.String(maxLength: 500));
            AlterColumn("dbo.Users", "Email", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Users", "Role", c => c.Int(nullable: false));
            CreateIndex("dbo.Bookings", "TourId");
            CreateIndex("dbo.Bookings", "UserId");
            CreateIndex("dbo.Users", "Email", unique: true);
            DropColumn("dbo.Bookings", "Bookingdate");
            DropColumn("dbo.Bookings", "Price");
            DropColumn("dbo.Bookings", "Startdate");
            DropColumn("dbo.Bookings", "Enddate");
            DropColumn("dbo.Bookings", "Guest");
            DropColumn("dbo.Bookings", "Transport");
            DropColumn("dbo.Bookings", "Namehotel");
            DropColumn("dbo.Tours", "Days");
            DropColumn("dbo.Tours", "Rating");
            DropColumn("dbo.Tours", "Avplace");
            DropColumn("dbo.Tours", "Hot");
            DropColumn("dbo.Tours", "TourType");
            DropColumn("dbo.Users", "PasswordHh");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Users", "PasswordHh", c => c.String(nullable: false));
            AddColumn("dbo.Tours", "TourType", c => c.String(nullable: false));
            AddColumn("dbo.Tours", "Hot", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tours", "Avplace", c => c.Int(nullable: false));
            AddColumn("dbo.Tours", "Rating", c => c.Double(nullable: false));
            AddColumn("dbo.Tours", "Days", c => c.Int(nullable: false));
            AddColumn("dbo.Bookings", "Namehotel", c => c.String(nullable: false, maxLength: 200));
            AddColumn("dbo.Bookings", "Transport", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.Bookings", "Guest", c => c.Int(nullable: false));
            AddColumn("dbo.Bookings", "Enddate", c => c.Int(nullable: false));
            AddColumn("dbo.Bookings", "Startdate", c => c.Int(nullable: false));
            AddColumn("dbo.Bookings", "Price", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Bookings", "Bookingdate", c => c.DateTime(nullable: false));
            DropForeignKey("dbo.TransportHotelBookings", "UserId", "dbo.Users");
            DropForeignKey("dbo.TransportHotelBookings", "TourId", "dbo.Tours");
            DropIndex("dbo.TransportHotelBookings", new[] { "TourId" });
            DropIndex("dbo.TransportHotelBookings", new[] { "UserId" });
            DropIndex("dbo.Users", new[] { "Email" });
            DropIndex("dbo.Bookings", new[] { "UserId" });
            DropIndex("dbo.Bookings", new[] { "TourId" });
            AlterColumn("dbo.Users", "Role", c => c.String(nullable: false));
            AlterColumn("dbo.Users", "Email", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tours", "ImageUrl", c => c.String(nullable: false));
            AlterColumn("dbo.Tours", "Region", c => c.String(nullable: false));
            AlterColumn("dbo.Tours", "Country", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tours", "Price", c => c.String(nullable: false));
            AlterColumn("dbo.Tours", "Description", c => c.String());
            AlterColumn("dbo.Tours", "Title", c => c.String(nullable: false, maxLength: 150));
            AlterColumn("dbo.Bookings", "Status", c => c.String(nullable: false, maxLength: 50));
            DropColumn("dbo.Users", "FullName");
            DropColumn("dbo.Tours", "UpdatedAt");
            DropColumn("dbo.Tours", "CreatedAt");
            DropColumn("dbo.Tours", "HotelName");
            DropColumn("dbo.Tours", "TransportType");
            DropColumn("dbo.Tours", "AvailableSeats");
            DropColumn("dbo.Tours", "EndDate");
            DropColumn("dbo.Tours", "StartDate");
            DropColumn("dbo.Tours", "IsHot");
            DropColumn("dbo.Tours", "Type");
            DropColumn("dbo.Bookings", "Comment");
            DropColumn("dbo.Bookings", "CreatedAt");
            DropColumn("dbo.Bookings", "TotalPrice");
            DropColumn("dbo.Bookings", "PeopleCount");
            DropTable("dbo.TransportHotelBookings");
            CreateIndex("dbo.Bookings", "Tourid");
            CreateIndex("dbo.Bookings", "Userid");
        }
    }
}
