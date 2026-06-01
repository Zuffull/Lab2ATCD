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
    public class TransportHotelBookingService : ITransportHotelBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TransportHotelBookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<TransportHotelBookingDto> GetAll()
        {
            return _unitOfWork.TransportHotelBookings
                .GetAll()
                .Select(MapToDto)
                .ToList();
        }

        public IEnumerable<TransportHotelBookingDto> GetByUserId(int userId)
        {
            return _unitOfWork.TransportHotelBookings
                .Find(b => b.UserId == userId)
                .Select(MapToDto)
                .ToList();
        }

        public TransportHotelBookingDto GetById(int id)
        {
            TransportHotelBooking booking = _unitOfWork.TransportHotelBookings.GetById(id);

            if (booking == null)
            {
                throw new NotFoundException("Transport or hotel booking was not found.");
            }

            return MapToDto(booking);
        }

        public TransportHotelBookingDto Create(CreateTransportHotelBookingDto dto)
        {
            ValidateCreateBooking(dto);

            User user = _unitOfWork.Users.GetById(dto.UserId);

            if (user == null)
            {
                throw new NotFoundException("User was not found.");
            }

            if (user.Role == UserRole.Guest)
            {
                throw new AccessDeniedException("Guest users cannot create bookings.");
            }

            if (dto.TourId.HasValue)
            {
                Tour tour = _unitOfWork.Tours.GetById(dto.TourId.Value);

                if (tour == null)
                {
                    throw new NotFoundException("Tour was not found.");
                }
            }

            AdditionalBookingType bookingType = ParseBookingType(dto.BookingType);

            TransportHotelBooking booking = new TransportHotelBooking
            {
                UserId = dto.UserId,
                TourId = dto.TourId,
                BookingType = bookingType,
                ProviderName = dto.ProviderName,
                TransportType = dto.TransportType,
                RouteFrom = dto.RouteFrom,
                RouteTo = dto.RouteTo,
                HotelName = dto.HotelName,
                RoomType = dto.RoomType,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Price = dto.Price,
                Status = AdditionalBookingStatus.Created,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.TransportHotelBookings.Add(booking);
            _unitOfWork.Save();

            return MapToDto(booking);
        }

        public TransportHotelBookingDto Confirm(int id)
        {
            TransportHotelBooking booking = _unitOfWork.TransportHotelBookings.GetById(id);

            if (booking == null)
            {
                throw new NotFoundException("Transport or hotel booking was not found.");
            }

            booking.Status = AdditionalBookingStatus.Confirmed;

            _unitOfWork.TransportHotelBookings.Update(booking);
            _unitOfWork.Save();

            return MapToDto(booking);
        }

        public TransportHotelBookingDto Cancel(int id)
        {
            TransportHotelBooking booking = _unitOfWork.TransportHotelBookings.GetById(id);

            if (booking == null)
            {
                throw new NotFoundException("Transport or hotel booking was not found.");
            }

            booking.Status = AdditionalBookingStatus.Cancelled;

            _unitOfWork.TransportHotelBookings.Update(booking);
            _unitOfWork.Save();

            return MapToDto(booking);
        }

        private static TransportHotelBookingDto MapToDto(TransportHotelBooking booking)
        {
            return new TransportHotelBookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                TourId = booking.TourId,
                BookingType = booking.BookingType.ToString(),
                ProviderName = booking.ProviderName,
                TransportType = booking.TransportType,
                RouteFrom = booking.RouteFrom,
                RouteTo = booking.RouteTo,
                HotelName = booking.HotelName,
                RoomType = booking.RoomType,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                Price = booking.Price,
                Status = booking.Status.ToString(),
                CreatedAt = booking.CreatedAt
            };
        }

        private static AdditionalBookingType ParseBookingType(string bookingType)
        {
            if (string.IsNullOrWhiteSpace(bookingType))
            {
                throw new ValidationException("Booking type is required.");
            }

            if (bookingType.Equals("TransportTicket", StringComparison.OrdinalIgnoreCase))
            {
                return AdditionalBookingType.TransportTicket;
            }

            if (bookingType.Equals("HotelRoom", StringComparison.OrdinalIgnoreCase))
            {
                return AdditionalBookingType.HotelRoom;
            }

            throw new ValidationException("Booking type must be TransportTicket or HotelRoom.");
        }

        private static void ValidateCreateBooking(CreateTransportHotelBookingDto dto)
        {
            if (dto == null)
            {
                throw new ValidationException("Booking data is empty.");
            }

            if (dto.UserId <= 0)
            {
                throw new ValidationException("User id is invalid.");
            }

            if (string.IsNullOrWhiteSpace(dto.BookingType))
            {
                throw new ValidationException("Booking type is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.ProviderName))
            {
                throw new ValidationException("Provider name is required.");
            }

            if (dto.StartDate == default(DateTime))
            {
                throw new ValidationException("Start date is required.");
            }

            if (dto.Price <= 0)
            {
                throw new ValidationException("Price must be greater than zero.");
            }

            if (dto.EndDate.HasValue && dto.EndDate.Value < dto.StartDate)
            {
                throw new ValidationException("End date cannot be earlier than start date.");
            }
        }
    }
}