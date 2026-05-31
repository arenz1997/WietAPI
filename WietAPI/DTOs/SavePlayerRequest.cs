using System.ComponentModel.DataAnnotations;

namespace WietAPI.DTOs
{
    public class SavePlayerRequest
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateTime DOB { get; set; }
        public AddressRequest PrimaryAddress { get; set; } = new AddressRequest();
        public AddressRequest? AlternateAddress { get; set; }
        public AddressRequest? OfficeAddress { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? DriversLicense { get; set; }
        public string? Passport { get; set; }
    }
}
