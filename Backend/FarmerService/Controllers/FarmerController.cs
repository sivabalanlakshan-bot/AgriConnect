using FarmerService.DTOs;
using FarmerService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FarmerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FarmerController : ControllerBase
    {
        

    public FarmerController(
    FarmerRegistrationService service,
    SupplyRequestService supplyRequestService,
    CropListingService cropListingService,
    FarmerOrderService farmerOrderService,
    FarmerDashboardService farmerDashboardService,
    JwtService jwtService)
{
    _service = service;
    _supplyRequestService = supplyRequestService;
    _cropListingService = cropListingService;
    _farmerOrderService = farmerOrderService;
    _dashboardService = farmerDashboardService;
    _jwtService = jwtService;
}

        [HttpPost("register")]
        public async Task<IActionResult> Register(FarmerRegisterDto dto)
        {
            try
            {
                var farmer = await _service.RegisterAsync(dto);

                return Ok(new
                {
                    message = "Farmer registered successfully",
                    farmerId = farmer.Id,
                    farmer.FullName,
                    farmer.Email
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost("login")]
public async Task<IActionResult> Login(FarmerLoginDto dto)
{
    var farmer = await _service.LoginAsync(dto);

    if (farmer == null)
        return Unauthorized("Invalid email or password.");

    var token = _jwtService.GenerateToken(farmer);

    return Ok(new
    {
        message = "Login successful",
        farmerId = farmer.Id,
        fullName = farmer.FullName,
        email = farmer.Email,
        token = token
    });
}

[Authorize]
[HttpPost("supply-request")]
public async Task<IActionResult> CreateSupplyRequest(
    CreateSupplyRequestDto dto)
{
    try
    {
        var farmerId = GetCurrentFarmerId();

        var request = await _supplyRequestService.CreateAsync(
            farmerId, dto);

        return Ok(request);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(ex.Message);
    }
}
[Authorize]
[HttpPost("crop-listing")]
public async Task<IActionResult> CreateCropListing(
    CreateCropListingDto dto)
{
    try
    {
        var farmerId = GetCurrentFarmerId();

        var listing = await _cropListingService.CreateAsync(
            farmerId, dto);

        return Ok(listing);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(ex.Message);
    }
}


[Authorize]
[HttpPost("orders")]
public async Task<IActionResult> CreateOrder(CreateFarmerOrderDto dto)
{
    try
    {
        var farmerId = GetCurrentFarmerId();

        var order = await _farmerOrderService.CreateAsync(
            farmerId, dto);

        return Ok(order);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(ex.Message);
    }
}


[Authorize]
[HttpGet("dashboard")]
public async Task<IActionResult> GetDashboard()
{
    var farmerId = GetCurrentFarmerId();

    var dashboard = await _dashboardService.GetDashboardAsync(farmerId);

    if (dashboard == null)
        return NotFound("Farmer not found.");

    return Ok(dashboard);
}



[Authorize]
[HttpGet("supply-requests")]
public async Task<IActionResult> GetSupplyRequests()
{
    var farmerId = GetCurrentFarmerId();

    var requests = await _supplyRequestService
        .GetByFarmerIdAsync(farmerId);

    return Ok(requests);
}


[Authorize]
[HttpGet("crop-listings")]
public async Task<IActionResult> GetCropListings()
{
    var farmerId = GetCurrentFarmerId();

    var listings = await _cropListingService
        .GetByFarmerIdAsync(farmerId);

    return Ok(listings);
}


[Authorize]
[HttpGet("orders")]
public async Task<IActionResult> GetOrders()
{
    var farmerId = GetCurrentFarmerId();

    var orders = await _farmerOrderService
        .GetByFarmerIdAsync(farmerId);

    return Ok(orders);
}


[Authorize]
[HttpPut("supply-requests/{requestId}")]
public async Task<IActionResult> UpdateSupplyRequest(
    int requestId,
    UpdateSupplyRequestDto dto)
{
    var farmerId = GetCurrentFarmerId();

    var request = await _supplyRequestService.UpdateAsync(
        requestId, farmerId, dto);

    if (request == null)
        return NotFound("Supply request not found.");

    return Ok(request);
}

[Authorize]
[HttpDelete("supply-requests/{requestId}")]
public async Task<IActionResult> DeleteSupplyRequest(int requestId)
{
    var farmerId = GetCurrentFarmerId();

    var result = await _supplyRequestService.DeleteAsync(
        requestId, farmerId);

    if (!result)
        return NotFound("Supply request not found.");

    return Ok("Supply request deleted successfully.");
}


[Authorize]
[HttpPut("crop-listings/{listingId}")]
public async Task<IActionResult> UpdateCropListing(
    int listingId,
    UpdateCropListingDto dto)
{
    var farmerId = GetCurrentFarmerId();

    try
    {
        var listing = await _cropListingService.UpdateAsync(
            listingId, farmerId, dto);

        if (listing == null)
            return NotFound("Crop listing not found.");

        return Ok(listing);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(ex.Message);
    }
}


[Authorize]
[HttpDelete("crop-listings/{listingId}")]
public async Task<IActionResult> DeleteCropListing(int listingId)
{
    var farmerId = GetCurrentFarmerId();

    var result = await _cropListingService.DeleteAsync(
        listingId, farmerId);

    if (!result)
        return NotFound("Crop listing not found.");

    return Ok("Crop listing deleted successfully.");
}



[Authorize]
[HttpGet("profile")]
public async Task<IActionResult> GetProfile()
{
    var farmerId = GetCurrentFarmerId();

    var profile = await _service.GetProfileAsync(farmerId);

    if (profile == null)
        return NotFound("Farmer not found.");

    return Ok(profile);
}


[Authorize]
[HttpPut("profile")]
public async Task<IActionResult> UpdateProfile(
    UpdateFarmerProfileDto dto)
{
    var farmerId = GetCurrentFarmerId();

    try
    {
        var profile = await _service.UpdateProfileAsync(
            farmerId, dto);

        if (profile == null)
            return NotFound("Farmer not found.");

        return Ok(profile);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(ex.Message);
    }
}

private int GetCurrentFarmerId()
{
    return int.Parse(
        User.FindFirst(ClaimTypes.NameIdentifier)!.Value
    );
}

private readonly SupplyRequestService _supplyRequestService;
private readonly CropListingService _cropListingService;
private readonly FarmerOrderService _farmerOrderService;
private readonly FarmerDashboardService _dashboardService;
private readonly FarmerRegistrationService _service;
private readonly JwtService _jwtService;

    }
}