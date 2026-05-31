using System.ComponentModel.DataAnnotations;

namespace WietAPI.DTOs
{
    public class RestaurantPlayerRequest
    {
        public int RestaurantId { get; set; }
        public int PlayerId { get; set; }
    }
}
