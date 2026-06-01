using TourAgency.BLL.DTO;

namespace TourAgency.BLL.Interfaces
{
    public interface IUserService
    {
        UserDto Register(RegisterUserDto dto);

        UserDto Login(LoginDto dto);

        UserDto GetById(int id);
    }
}