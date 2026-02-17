using Microsoft.AspNetCore.Mvc;
using RentalApp.API.Models;
using RentalApp.API.Models.DTO;
using RentalApp.API.Services;

namespace RentalApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalController : ControllerBase
{
    private readonly IRentalService _rentalService;

    public RentalController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    [HttpPost("pickup")]
    [ProducesResponseType(typeof(RentalDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RentalDto>> RegisterPickup([FromBody] CarPickupRegisterRequest request)
    {
        try
        {
            var rental = await _rentalService.RegisterPickupAsync(request);
            return CreatedAtAction(nameof(GetRentalByBookingNumber), new { bookingNumber = rental.BookingNumber }, rental);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{bookingNumber}")]
      [ProducesResponseType(typeof(RentalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RentalDto>> GetRentalByBookingNumber(string bookingNumber)
    {
        try
        {
            var rental = await _rentalService.GetRentalByBookingNumberAsync(bookingNumber);
            
            if (rental == null)
            {
                return NotFound(new { message = "Rental not found" });
            }

            return Ok(rental);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{bookingNumber}/return")]
    [ProducesResponseType(typeof(RentalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RentalDto>> RegisterReturn(string bookingNumber, [FromBody] CarReturnRegisterRequest request)
    {
        try
        {
             var rental = await _rentalService.RegisterReturnAsync(bookingNumber, request);
             return Ok(rental);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {            
            return BadRequest(new { message = ex.Message });
        }
    }
}
