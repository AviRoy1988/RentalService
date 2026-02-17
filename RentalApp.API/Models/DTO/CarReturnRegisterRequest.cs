using System.ComponentModel.DataAnnotations;

namespace RentalApp.API.Models.DTO;
public class CarReturnRegisterRequest
{
    [Required(ErrorMessage = "Return date is required.")]
    public DateTime ReturnDate { get; set; }
    [Required(ErrorMessage = "Return meter reading is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Return meter reading must be a non-negative integer.")]
    public int ReturnMeterReading { get; set; }
}