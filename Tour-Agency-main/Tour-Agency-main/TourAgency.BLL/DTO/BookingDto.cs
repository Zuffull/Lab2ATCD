using System;

namespace TourAgency.BLL.DTO
{
    public class BookingDto
    {
        public int Id { get; set; }

        public int TourId { get; set; }

        public string TourTitle { get; set; }

        public int UserId { get; set; }

        public int PeopleCount { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Comment { get; set; }
    }
}