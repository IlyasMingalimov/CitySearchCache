using AutoMapper;
using CitySearchCache.Interfaces;
using CitySearchCache.WebApi.EndpointModels;
using Microsoft.AspNetCore.Mvc;

namespace CitySearchCache.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AddressController(IAddressService addressService, ILogger<AddressController> logger, IMapper mapper) : ControllerBase
{
    [HttpGet("suggest")]
    public async Task<ActionResult<IEnumerable<SuggestAddressResponseModel>>> SuggestAddress([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Query parameter is required");
        }

        try
        {
            var results = await addressService.SuggestAddressAsync(query);
            return Ok(mapper.Map<IEnumerable<SuggestAddressResponseModel>>(results));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while suggesting address");
            return StatusCode(500, "Internal server error");
        }
    }
}