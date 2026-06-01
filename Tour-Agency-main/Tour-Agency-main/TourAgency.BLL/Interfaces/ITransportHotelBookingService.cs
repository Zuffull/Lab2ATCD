using System.Collections.Generic;
using TourAgency.BLL.DTO;

namespace TourAgency.BLL.Interfaces
{
    public interface ITransportHotelBookingService
    {
        IEnumerable<TransportHotelBookingDto> GetAll();

        IEnumerable<TransportHotelBookingDto> GetByUserId(int userId);

        TransportHotelBookingDto GetById(int id);

        TransportHotelBookingDto Create(CreateTransportHotelBookingDto dto);

        TransportHotelBookingDto Confirm(int id);

        TransportHotelBookingDto Cancel(int id);
    }
}