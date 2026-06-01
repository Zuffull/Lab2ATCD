using System;
using TourAgency.DAL.Entities;

namespace TourAgency.DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }

        IRepository<Tour> Tours { get; }

        IRepository<Booking> Bookings { get; }

        IRepository<TransportHotelBooking> TransportHotelBookings { get; }

        void Save();
    }
}