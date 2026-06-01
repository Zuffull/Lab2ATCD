using System;

namespace TourAgency.BLL.DTO
{
    public class TourFilterDto
    {
        public string Search { get; set; }

        public string Country { get; set; }

        public string Region { get; set; }

        public string Type { get; set; }

        public bool? IsHot { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public DateTime? StartDateFrom { get; set; }

        public DateTime? StartDateTo { get; set; }
    }
}