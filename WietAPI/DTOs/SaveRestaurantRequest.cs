using System.ComponentModel.DataAnnotations;

namespace WietAPI.DTOs
{
    public class SaveRestaurantRequest
    {
        public string Name { get; set; } = "";
        public int Address { get; set; }
        public string? ContactNumber { get; set; }
        public string? HoursOfOperation { get; set; }
    }
}
