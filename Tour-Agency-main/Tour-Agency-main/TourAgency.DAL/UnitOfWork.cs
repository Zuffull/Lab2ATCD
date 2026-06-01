using TourAgency.DAL.Context;
using TourAgency.DAL.Entities;
using TourAgency.DAL.Interfaces;
using TourAgency.DAL.Repositories;

namespace TourAgency.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TourAgencyContext _context;

        private IRepository<User> _users;
        private IRepository<Tour> _tours;
        private IRepository<Booking> _bookings;
        private IRepository<TransportHotelBooking> _transportHotelBookings;

        public UnitOfWork()
        {
            _context = new TourAgencyContext();
        }

        public IRepository<User> Users
        {
            get
            {
                return _users ?? (_users = new Repository<User>(_context));
            }
        }

        public IRepository<Tour> Tours
        {
            get
            {
                return _tours ?? (_tours = new Repository<Tour>(_context));
            }
        }

        public IRepository<Booking> Bookings
        {
            get
            {
                return _bookings ?? (_bookings = new Repository<Booking>(_context));
            }
        }

        public IRepository<TransportHotelBooking> TransportHotelBookings
        {
            get
            {
                return _transportHotelBookings ??
                       (_transportHotelBookings = new Repository<TransportHotelBooking>(_context));
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}