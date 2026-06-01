using System;
using System.Net;
using System.Web.Http;
using BST_25_1_2.Filters;
using TourAgency.BLL.DTO;
using TourAgency.BLL.Exceptions;
using TourAgency.BLL.Interfaces;
using TourAgency.BLL.Services;
using TourAgency.DAL;
using TourAgency.DAL.Entities;

namespace BST_25_1_2.Controllers
{
    [RoutePrefix("api/transport-hotel-bookings")]
    public class TransportHotelBookingsController : ApiController
    {
        private readonly ITransportHotelBookingService _transportHotelBookingService;

        public TransportHotelBookingsController()
        {
            _transportHotelBookingService = new TransportHotelBookingService(new UnitOfWork());
        }

        [HttpGet]
        [Route("")]
        [RoleAuthorize(UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult GetAll()
        {
            try
            {
                return Ok(_transportHotelBookingService.GetAll());
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        [RoleAuthorize(UserRole.Registered, UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                return Ok(_transportHotelBookingService.GetById(id));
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

        [HttpGet]
        [Route("user/{userId:int}")]
        [RoleAuthorize(UserRole.Registered, UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult GetByUserId(int userId)
        {
            try
            {
                return Ok(_transportHotelBookingService.GetByUserId(userId));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("")]
        [RoleAuthorize(UserRole.Registered, UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult Create([FromBody] CreateTransportHotelBookingDto dto)
        {
            try
            {
                TransportHotelBookingDto createdBooking =
                    _transportHotelBookingService.Create(dto);

                return Content(HttpStatusCode.Created, createdBooking);
            }
            catch (ValidationException ex)
            {
                return Content(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (NotFoundException ex)
            {
                return Content(HttpStatusCode.NotFound, ex.Message);
            }
            catch (AccessDeniedException ex)
            {
                return Content(HttpStatusCode.Forbidden, ex.Message);
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("{id:int}/confirm")]
        [RoleAuthorize(UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult Confirm(int id)
        {
            try
            {
                return Ok(_transportHotelBookingService.Confirm(id));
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

        [HttpPut]
        [Route("{id:int}/cancel")]
        [RoleAuthorize(UserRole.Registered, UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult Cancel(int id)
        {
            try
            {
                return Ok(_transportHotelBookingService.Cancel(id));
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