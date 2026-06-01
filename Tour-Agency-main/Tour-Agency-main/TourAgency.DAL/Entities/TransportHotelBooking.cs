using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourAgency.DAL.Entities
{
    public enum AdditionalBookingType
    {
        TransportTicket = 0,
        HotelRoom = 1
    }

    public enum AdditionalBookingStatus
    {
        Created = 0,
        Confirmed = 1,
        Cancelled = 2
    }

    public class TransportHotelBooking
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public int? TourId { get; set; }

        [ForeignKey("TourId")]
        public virtual Tour Tour { get; set; }

        public AdditionalBookingType BookingType { get; set; }

        [Required]
        [StringLength(120)]
        public string ProviderName { get; set; }

        [StringLength(120)]
        public string TransportType { get; set; }

        [StringLength(120)]
        public string RouteFrom { get; set; }

        [StringLength(120)]
        public string RouteTo { get; set; }

        [StringLength(160)]
        public string HotelName { get; set; }

        [StringLength(80)]
        public string RoomType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal Price { get; set; }

        public AdditionalBookingStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public TransportHotelBooking()
        {
            Status = AdditionalBookingStatus.Created;
            CreatedAt = DateTime.UtcNow;
        }
    }
}