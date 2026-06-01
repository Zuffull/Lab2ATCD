using System.Linq;
using TourAgency.BLL.DTO;
using TourAgency.BLL.Exceptions;
using TourAgency.BLL.Interfaces;
using TourAgency.BLL.Security;
using TourAgency.DAL.Entities;
using TourAgency.DAL.Interfaces;

namespace TourAgency.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public UserDto Register(RegisterUserDto dto)
        {
            ValidateRegister(dto);

            User existingUser = _unitOfWork.Users
                .Find(u => u.Email.ToLower() == dto.Email.ToLower())
                .FirstOrDefault();

            if (existingUser != null)
            {
                throw new ValidationException("User with this email already exists.");
            }

            User user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role = UserRole.Registered
            };

            _unitOfWork.Users.Add(user);
            _unitOfWork.Save();

            return MapToDto(user);
        }

        public UserDto Login(LoginDto dto)
        {
            ValidateLogin(dto);

            User user = _unitOfWork.Users
                .Find(u => u.Email.ToLower() == dto.Email.ToLower())
                .FirstOrDefault();

            if (user == null)
            {
                throw new AccessDeniedException("Invalid email or password.");
            }

            bool isPasswordValid = PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                throw new AccessDeniedException("Invalid email or password.");
            }

            return MapToDto(user);
        }

        public UserDto GetById(int id)
        {
            User user = _unitOfWork.Users.GetById(id);

            if (user == null)
            {
                throw new NotFoundException("User was not found.");
            }

            return MapToDto(user);
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }

        private static void ValidateRegister(RegisterUserDto dto)
        {
            if (dto == null)
            {
                throw new ValidationException("Registration data is empty.");
            }

            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                throw new ValidationException("Full name is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ValidationException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ValidationException("Password is required.");
            }

            if (dto.Password.Length < 6)
            {
                throw new ValidationException("Password must contain at least 6 characters.");
            }
        }

        private static void ValidateLogin(LoginDto dto)
        {
            if (dto == null)
            {
                throw new ValidationException("Login data is empty.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ValidationException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ValidationException("Password is required.");
            }
        }
    }
}