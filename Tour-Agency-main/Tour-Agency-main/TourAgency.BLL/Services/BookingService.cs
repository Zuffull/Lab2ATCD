using System;
using System.Collections.Generic;
using System.Linq;
using TourAgency.BLL.DTO;
using TourAgency.BLL.Exceptions;
using TourAgency.BLL.Interfaces;
using TourAgency.DAL.Entities;
using TourAgency.DAL.Interfaces;

namespace TourAgency.BLL.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<BookingDto> GetAll()
        {
            return _unitOfWork.Bookings
                .GetAll()
                .Select(MapToDto)
                .ToList();
        }

        public IEnumerable<BookingDto> GetByUserId(int userId)
        {
            return _unitOfWork.Bookings
                .Find(b => b.UserId == userId)
                .Select(MapToDto)
                .ToList();
        }

        public BookingDto GetById(int id)
        {
            Booking booking = _unitOfWork.Bookings.GetById(id);

            if (booking == null)
            {
                throw new NotFoundException("Booking was not found.");
            }

            return MapToDto(booking);
        }

        public BookingDto Create(CreateBookingDto dto)
        {
            ValidateCreateBooking(dto);

            Tour tour = _unitOfWork.Tours.GetById(dto.TourId);

            if (tour == null)
            {
                throw new NotFoundException("Tour was not found.");
            }

            User user = _unitOfWork.Users.GetById(dto.UserId);

            if (user == null)
            {
                throw new NotFoundException("User was not found.");
            }

            if (user.Role == UserRole.Guest)
            {
                throw new AccessDeniedException("Guest users cannot book tours.");
            }

            if (tour.AvailableSeats < dto.PeopleCount)
            {
                throw new ValidationException("Not enough available seats for this tour.");
            }

            Booking booking = new Booking
            {
                TourId = dto.TourId,
                UserId = dto.UserId,
                PeopleCount = dto.PeopleCount,
                TotalPrice = tour.Price * dto.PeopleCount,
                Status = BookingStatus.Created,
                CreatedAt = DateTime.UtcNow,
                Comment = dto.Comment
            };

            tour.AvailableSeats -= dto.PeopleCount;
            tour.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Bookings.Add(booking);
            _unitOfWork.Tours.Update(tour);
            _unitOfWork.Save();

            return MapToDto(booking);
        }

        public BookingDto Confirm(int id)
        {
            Booking booking = _unitOfWork.Bookings.GetById(id);

            if (booking == null)
            {
                throw new NotFoundException("Booking was not found.");
            }

            booking.Status = BookingStatus.Confirmed;

            _unitOfWork.Bookings.Update(booking);
            _unitOfWork.Save();

            return MapToDto(booking);
        }

        public BookingDto Cancel(int id)
        {
            Booking booking = _unitOfWork.Bookings.GetById(id);

            if (booking == null)
            {
                throw new NotFoundException("Booking was not found.");
            }

            if (booking.Status != BookingStatus.Cancelled)
            {
                Tour tour = _unitOfWork.Tours.GetById(booking.TourId);

                if (tour != null)
                {
                    tour.AvailableSeats += booking.PeopleCount;
                    tour.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.Tours.Update(tour);
                }
            }

            booking.Status = BookingStatus.Cancelled;

            _unitOfWork.Bookings.Update(booking);
            _unitOfWork.Save();

            return MapToDto(booking);
        }

        private static BookingDto MapToDto(Booking booking)
        {
            return new BookingDto
            {
                Id = booking.Id,
                TourId = booking.TourId,
                TourTitle = booking.Tour != null ? booking.Tour.Title : null,
                UserId = booking.UserId,
                PeopleCount = booking.PeopleCount,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                CreatedAt = booking.CreatedAt,
                Comment = booking.Comment
            };
        }

        private static void ValidateCreateBooking(CreateBookingDto dto)
        {
            if (dto == null)
            {
                throw new ValidationException("Booking data is empty.");
            }

            if (dto.TourId <= 0)
            {
                throw new ValidationException("Tour id is invalid.");
            }

            if (dto.UserId <= 0)
            {
                throw new ValidationException("User id is invalid.");
            }

            if (dto.PeopleCount <= 0)
            {
                throw new ValidationException("People count must be greater than zero.");
            }
        }
    }
}