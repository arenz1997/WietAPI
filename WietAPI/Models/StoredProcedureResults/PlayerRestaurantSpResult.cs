namespace WietAPI.Models.StoredProcedureResults
{
    public class PlayerRestaurantSpResult
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = "";
        public DateTime DOB { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? DriversLicense { get; set; }
        public string? Passport { get; set; }
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = "";
        public int RestaurantAddress { get; set; }
        public string? ContactNumber { get; set; }
        public string? HoursOfOperation { get; set; }
        public bool IsFavouriteRestaurant { get; set; }
        public bool Linked { get; set; }
    }
}
