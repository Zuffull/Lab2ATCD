using System;
using System.Net;
using System.Web.Http;
using TourAgency.BLL.DTO;
using TourAgency.BLL.Exceptions;
using TourAgency.BLL.Interfaces;
using TourAgency.BLL.Services;
using TourAgency.DAL;

namespace BST_25_1_2.Controllers
{
    [RoutePrefix("api/users")]
    public class UsersController : ApiController
    {
        private readonly IUserService _userService;

        public UsersController()
        {
            _userService = new UserService(new UnitOfWork());
        }

        [HttpPost]
        [Route("register")]
        public IHttpActionResult Register([FromBody] RegisterUserDto dto)
        {
            try
            {
                UserDto user = _userService.Register(dto);
                return Content(HttpStatusCode.Created, user);
            }
            catch (ValidationException ex)
            {
                return Content(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                string error = ex.Message;

                if (ex.InnerException != null)
                {
                    error += " | Inner: " + ex.InnerException.Message;
                }

                if (ex.InnerException?.InnerException != null)
                {
                    error += " | Inner inner: " + ex.InnerException.InnerException.Message;
                }

                return Content(HttpStatusCode.InternalServerError, error);
            }
        }

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] LoginDto dto)
        {
            try
            {
                UserDto user = _userService.Login(dto);
                return Ok(user);
            }
            catch (ValidationException ex)
            {
                return Content(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (AccessDeniedException ex)
            {
                return Content(HttpStatusCode.Unauthorized, ex.Message);
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                UserDto user = _userService.GetById(id);
                return Ok(user);
            }
            catch (NotFoundException ex)
            {
                return Content(HttpStatusCode.NotFound, ex.Message);
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}