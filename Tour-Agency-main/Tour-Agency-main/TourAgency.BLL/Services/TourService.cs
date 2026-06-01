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
    public class TourService : ITourService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TourService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<TourDto> GetAll()
        {
            return _unitOfWork.Tours
                .GetAll()
                .Select(MapToDto)
                .ToList();
        }

        public IEnumerable<TourDto> GetFiltered(TourFilterDto filter)
        {
            IEnumerable<Tour> tours = _unitOfWork.Tours.GetAll();

            if (filter == null)
            {
                return tours.Select(MapToDto).ToList();
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                string search = filter.Search.ToLower();

                tours = tours.Where(t =>
                    (!string.IsNullOrEmpty(t.Title) && t.Title.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(t.Description) && t.Description.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(t.Country) && t.Country.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(t.Region) && t.Region.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(t.Type) && t.Type.ToLower().Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(filter.Country))
            {
                tours = tours.Where(t => t.Country != null &&
                                         t.Country.ToLower() == filter.Country.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(filter.Region))
            {
                tours = tours.Where(t => t.Region != null &&
                                         t.Region.ToLower() == filter.Region.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(filter.Type))
            {
                tours = tours.Where(t => t.Type != null &&
                                         t.Type.ToLower() == filter.Type.ToLower());
            }

            if (filter.IsHot.HasValue)
            {
                tours = tours.Where(t => t.IsHot == filter.IsHot.Value);
            }

            if (filter.MinPrice.HasValue)
            {
                tours = tours.Where(t => t.Price >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                tours = tours.Where(t => t.Price <= filter.MaxPrice.Value);
            }

            if (filter.StartDateFrom.HasValue)
            {
                tours = tours.Where(t => t.StartDate >= filter.StartDateFrom.Value);
            }

            if (filter.StartDateTo.HasValue)
            {
                tours = tours.Where(t => t.StartDate <= filter.StartDateTo.Value);
            }

            return tours.Select(MapToDto).ToList();
        }

        public TourDto GetById(int id)
        {
            Tour tour = _unitOfWork.Tours.GetById(id);

            if (tour == null)
            {
                throw new NotFoundException("Tour was not found.");
            }

            return MapToDto(tour);
        }

        public TourDto Create(CreateTourDto dto)
        {
            ValidateCreateTour(dto);

            Tour tour = new Tour
            {
                Title = dto.Title,
                Description = dto.Description,
                Country = dto.Country,
                Region = dto.Region,
                Type = dto.Type,
                IsHot = dto.IsHot,
                Price = dto.Price,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                AvailableSeats = dto.AvailableSeats,
                TransportType = dto.TransportType,
                HotelName = dto.HotelName,
                ImageUrl = dto.ImageUrl,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _unitOfWork.Tours.Add(tour);
            _unitOfWork.Save();

            return MapToDto(tour);
        }

        public TourDto Update(UpdateTourDto dto)
        {
            ValidateUpdateTour(dto);

            Tour tour = _unitOfWork.Tours.GetById(dto.Id);

            if (tour == null)
            {
                throw new NotFoundException("Tour was not found.");
            }

            tour.Title = dto.Title;
            tour.Description = dto.Description;
            tour.Country = dto.Country;
            tour.Region = dto.Region;
            tour.Type = dto.Type;
            tour.IsHot = dto.IsHot;
            tour.Price = dto.Price;
            tour.StartDate = dto.StartDate;
            tour.EndDate = dto.EndDate;
            tour.AvailableSeats = dto.AvailableSeats;
            tour.TransportType = dto.TransportType;
            tour.HotelName = dto.HotelName;
            tour.ImageUrl = dto.ImageUrl;
            tour.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Tours.Update(tour);
            _unitOfWork.Save();

            return MapToDto(tour);
        }

        public void Delete(int id)
        {
            Tour tour = _unitOfWork.Tours.GetById(id);

            if (tour == null)
            {
                throw new NotFoundException("Tour was not found.");
            }

            _unitOfWork.Tours.Delete(tour);
            _unitOfWork.Save();
        }

        private static TourDto MapToDto(Tour tour)
        {
            return new TourDto
            {
                Id = tour.Id,
                Title = tour.Title,
                Description = tour.Description,
                Country = tour.Country,
                Region = tour.Region,
                Type = tour.Type,
                IsHot = tour.IsHot,
                Price = tour.Price,
                StartDate = tour.StartDate,
                EndDate = tour.EndDate,
                AvailableSeats = tour.AvailableSeats,
                TransportType = tour.TransportType,
                HotelName = tour.HotelName,
                ImageUrl = tour.ImageUrl
            };
        }

        private static void ValidateCreateTour(CreateTourDto dto)
        {
            if (dto == null)
            {
                throw new ValidationException("Tour data is empty.");
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ValidationException("Tour title is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Country))
            {
                throw new ValidationException("Country is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Type))
            {
                throw new ValidationException("Tour type is required.");
            }

            if (dto.Price <= 0)
            {
                throw new ValidationException("Price must be greater than zero.");
            }

            if (dto.AvailableSeats < 0)
            {
                throw new ValidationException("Available seats cannot be negative.");
            }

            if (dto.EndDate < dto.StartDate)
            {
                throw new ValidationException("End date cannot be earlier than start date.");
            }
        }

        private static void ValidateUpdateTour(UpdateTourDto dto)
        {
            if (dto == null)
            {
                throw new ValidationException("Tour data is empty.");
            }

            if (dto.Id <= 0)
            {
                throw new ValidationException("Tour id is invalid.");
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ValidationException("Tour title is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Country))
            {
                throw new ValidationException("Country is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Type))
            {
                throw new ValidationException("Tour type is required.");
            }

            if (dto.Price <= 0)
            {
                throw new ValidationException("Price must be greater than zero.");
            }

            if (dto.AvailableSeats < 0)
            {
                throw new ValidationException("Available seats cannot be negative.");
            }

            if (dto.EndDate < dto.StartDate)
            {
                throw new ValidationException("End date cannot be earlier than start date.");
            }
        }
    }
}