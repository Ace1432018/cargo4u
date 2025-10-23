using Cargo4You_application.Abstractions.Repositories;
using Cargo4You_application.Dtos;
using Cargo4You_application.Mappers;
using Cargo4You_application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Cargo4You.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PackageController : ControllerBase
{
    private readonly IPriceCalculatorService _priceCalculatorService;
    private readonly ICustomerRequestRepository _customerRequestRepository;


    public PackageController(
        IPriceCalculatorService priceCalculatorService,
        ICustomerRequestRepository customerRequestRepository)
    {
        _priceCalculatorService = priceCalculatorService;
        _customerRequestRepository = customerRequestRepository;
    }


    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] PackageDto packageDto)
    {
        try
        {
            var package = PackageMapper.ToDomain(packageDto);
            var result = _priceCalculatorService.CalculatePackage(package);
            var request = PackageMapper.ToCustomerRequest(package, result.CourierName, result.Price);

            await _customerRequestRepository.AddAsync(request);

            return Ok(new
            {
                bestCourier = result.CourierName,
                bestPrice = result.Price
            });

        }

        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (System.Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests()
    {
        var requests = await _customerRequestRepository.GetAllAsync();
        var response = requests.Select(r => new
        {
            r.Weight,
            r.Height,
            r.Width,
            r.Depth,
            r.BestCourierName,
            r.BestPrice,
            r.RequestedAt
        });
        
        return Ok(response);
    }
} 
   