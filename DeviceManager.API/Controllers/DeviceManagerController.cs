using DeviceManager.API.Domain;
using DeviceManager.API.Enums;
using DeviceManager.Services.Requests;
using DeviceManager.Services.Responses;
using Microsoft.AspNetCore.Mvc;

namespace DeviceManager.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DeviceManagerController : ControllerBase
    {

        [HttpPost("devices")]
        public async Task<IActionResult> Create([FromBody] CreateDeviceRequest request)
        {
            return Ok();
        }

        [HttpPut("devices/{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] FullUpdateDeviceRequest request)
        {
            return Ok();
        }

        [HttpPatch("devices/{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDeviceRequest request)
        {
            return Ok();
        }

        [HttpGet("devices/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            return Ok();
        }

        [HttpGet("devices")]
        public async Task<IActionResult> GetAll()
        {
            return Ok();
        }

        [HttpGet("devices/brand/{brand}")]
        public async Task<IActionResult> GetByBrand(string brand)
        {
            return Ok();
        }

        [HttpGet("devices/state/{state}")]
        public async Task<IActionResult> GetByState(DeviceState state)
        {
            return Ok();
        }

        [HttpDelete("devices/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            return Ok();
        }
    }
}
