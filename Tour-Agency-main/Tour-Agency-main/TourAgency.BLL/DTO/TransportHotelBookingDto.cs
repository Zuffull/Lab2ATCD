using System;

namespace TourAgency.BLL.DTO
{
    public class TransportHotelBookingDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int? TourId { get; set; }

        public string BookingType { get; set; }

        public string ProviderName { get; set; }

        public string TransportType { get; set; }

        public string RouteFrom { get; set; }

        public string RouteTo { get; set; }

        public string HotelName { get; set; }

        public string RoomType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}