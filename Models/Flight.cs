using System.ComponentModel.DataAnnotations;

namespace Flight.Models
{
    public class Flight
    {
        [Key]
        [Required(ErrorMessage = "Please enter a flight number.")]
        [StringLength(10, ErrorMessage = "Flight number must be 10 characters or less.")]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a departure city.")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a destination city.")]
        public string To { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a date.")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Please enter a price.")]
        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }
    }
}