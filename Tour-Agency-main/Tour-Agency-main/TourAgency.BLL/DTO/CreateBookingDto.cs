namespace TourAgency.BLL.DTO
{
    public class CreateBookingDto
    {
        public int TourId { get; set; }

        public int UserId { get; set; }

        public int PeopleCount { get; set; }

        public string Comment { get; set; }
    }
}