using System.ComponentModel.DataAnnotations;

namespace RentalApp.API.Models.DTO;
public class CarPickupRegisterRequest
{
    [Required(ErrorMessage = "Registration number is required.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Registration number must be exactly 6 characters long.")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Social security number is required.")]
    [StringLength(12, ErrorMessage = "Social security number must be less than 12 characters long.", MinimumLength = 10)]
    public string SocialSecurityNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Car category is required.")]
    [EnumDataType(typeof(CarCategory), ErrorMessage = "Invalid car category.")]
    public CarCategory Category { get; set; }
    [Required(ErrorMessage = "Pickup date is required.")]
    [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
    public DateTime PickupDate { get; set; }
    [Required(ErrorMessage = "Pickup meter reading is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Pickup meter reading must be a non-negative integer.")]
    public int PickupMeterReading { get; set; }
}