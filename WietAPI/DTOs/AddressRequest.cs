using System.ComponentModel.DataAnnotations;

namespace WietAPI.DTOs
{
    public class AddressRequest
    {
        public string? StreetNumber { get; set; }
        public string AddressLine1 { get; set; } = "";
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = "";
        public string? State { get; set; }
        public string? Postal { get; set; }
        public string Country { get; set; } = "";
    }
}
