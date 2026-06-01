using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TourAgency.DAL.Entities
{
    public enum UserRole
    {
        Guest = 0,
        Registered = 1,
        Manager = 2,
        Administrator = 3
    }

    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string FullName { get; set; }

        [Required]
        [StringLength(120)]
        public string Email { get; set; }

        [Required]
        public UserRole Role { get; set; }
        
        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; }
        
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<TransportHotelBooking> TransportHotelBookings { get; set; }

        public User()
        {
            Bookings = new List<Booking>();
            TransportHotelBookings = new List<TransportHotelBooking>();
        }
    }
}