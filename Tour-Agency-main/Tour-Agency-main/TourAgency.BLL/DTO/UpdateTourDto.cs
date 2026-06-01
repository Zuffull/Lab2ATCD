using System;

namespace TourAgency.BLL.DTO
{
    public class UpdateTourDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Country { get; set; }

        public string Region { get; set; }

        public string Type { get; set; }

        public bool IsHot { get; set; }

        public decimal Price { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int AvailableSeats { get; set; }

        public string TransportType { get; set; }

        public string HotelName { get; set; }

        public string ImageUrl { get; set; }
    }
}