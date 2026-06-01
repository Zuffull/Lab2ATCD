using System.Collections.Generic;
using TourAgency.BLL.DTO;

namespace TourAgency.BLL.Interfaces
{
    public interface IBookingService
    {
        IEnumerable<BookingDto> GetAll();

        IEnumerable<BookingDto> GetByUserId(int userId);

        BookingDto GetById(int id);

        BookingDto Create(CreateBookingDto dto);

        BookingDto Confirm(int id);

        BookingDto Cancel(int id);
    }
}