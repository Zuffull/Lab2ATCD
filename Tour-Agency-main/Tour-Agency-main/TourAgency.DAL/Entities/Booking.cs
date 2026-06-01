using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourAgency.DAL.Entities
{
    public enum BookingStatus
    {
        Created = 0,
        Confirmed = 1,
        Cancelled = 2
    }

    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int TourId { get; set; }

        [ForeignKey("TourId")]
        public virtual Tour Tour { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [Range(1, 100)]
        public int PeopleCount { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; }

        public Booking()
        {
            PeopleCount = 1;
            Status = BookingStatus.Created;
            CreatedAt = DateTime.UtcNow;
        }
    }
}