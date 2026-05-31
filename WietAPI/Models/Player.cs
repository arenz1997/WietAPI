using System.Net;

namespace WietAPI.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime DOB { get; set; }
        public Address PrimaryAddress { get; set; } = new();
        public Address? AlternateAddress { get; set; }
        public Address? OfficeAddress { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? DriversLicense { get; set; }
        public string? Passport { get; set; }
    }
}
