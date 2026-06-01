using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TourAgency.DAL.Entities
{
    public class Tour
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Title { get; set; }

        [StringLength(2000)]
        public string Description { get; set; }

        [Required]
        [StringLength(80)]
        public string Country { get; set; }

        [StringLength(80)]
        public string Region { get; set; }

        [Required]
        [StringLength(60)]
        public string Type { get; set; }

        public bool IsHot { get; set; }

        public decimal Price { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int AvailableSeats { get; set; }

        [StringLength(120)]
        public string TransportType { get; set; }

        [StringLength(160)]
        public string HotelName { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }

        public Tour()
        {
            Bookings = new List<Booking>();
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}