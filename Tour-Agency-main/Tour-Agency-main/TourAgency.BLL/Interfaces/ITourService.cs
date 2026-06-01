using System.Collections.Generic;
using TourAgency.BLL.DTO;

namespace TourAgency.BLL.Interfaces
{
    public interface ITourService
    {
        IEnumerable<TourDto> GetAll();

        IEnumerable<TourDto> GetFiltered(TourFilterDto filter);

        TourDto GetById(int id);

        TourDto Create(CreateTourDto dto);

        TourDto Update(UpdateTourDto dto);

        void Delete(int id);
    }
}