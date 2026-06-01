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
    [RoutePrefix("api/tours")]
    public class ToursController : ApiController
    {
        private readonly ITourService _tourService;

        public ToursController()
        {
            _tourService = new TourService(new UnitOfWork());
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                return Ok(_tourService.GetAll());
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("filter")]
        public IHttpActionResult GetFiltered(
            string search = null,
            string country = null,
            string region = null,
            string type = null,
            bool? isHot = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            DateTime? startDateFrom = null,
            DateTime? startDateTo = null)
        {
            try
            {
                TourFilterDto filter = new TourFilterDto
                {
                    Search = search,
                    Country = country,
                    Region = region,
                    Type = type,
                    IsHot = isHot,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    StartDateFrom = startDateFrom,
                    StartDateTo = startDateTo
                };

                return Ok(_tourService.GetFiltered(filter));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("hot")]
        public IHttpActionResult GetHotTours()
        {
            try
            {
                TourFilterDto filter = new TourFilterDto
                {
                    IsHot = true
                };

                return Ok(_tourService.GetFiltered(filter));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("type/{type}")]
        public IHttpActionResult GetByType(string type)
        {
            try
            {
                TourFilterDto filter = new TourFilterDto
                {
                    Type = type
                };

                return Ok(_tourService.GetFiltered(filter));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("country/{country}")]
        public IHttpActionResult GetByCountry(string country)
        {
            try
            {
                TourFilterDto filter = new TourFilterDto
                {
                    Country = country
                };

                return Ok(_tourService.GetFiltered(filter));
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
                return Ok(_tourService.GetById(id));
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

        [HttpPost]
        [Route("")]
        [RoleAuthorize(UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult Create([FromBody] CreateTourDto dto)
        {
            try
            {
                TourDto createdTour = _tourService.Create(dto);
                return Content(HttpStatusCode.Created, createdTour);
            }
            catch (ValidationException ex)
            {
                return Content(HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        [RoleAuthorize(UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult Update(int id, [FromBody] UpdateTourDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return Content(HttpStatusCode.BadRequest, "Tour data is empty.");
                }

                dto.Id = id;

                TourDto updatedTour = _tourService.Update(dto);
                return Ok(updatedTour);
            }
            catch (ValidationException ex)
            {
                return Content(HttpStatusCode.BadRequest, ex.Message);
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

        [HttpDelete]
        [Route("{id:int}")]
        [RoleAuthorize(UserRole.Manager, UserRole.Administrator)]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                _tourService.Delete(id);
                return Ok("Tour was deleted successfully.");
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