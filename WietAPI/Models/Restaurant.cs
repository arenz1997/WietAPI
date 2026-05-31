namespace WietAPI.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Address { get; set; }
        public string? ContactNumber { get; set; }
        public string? HoursOfOperation { get; set; }
    }
}
