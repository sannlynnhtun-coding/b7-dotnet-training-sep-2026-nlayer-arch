using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sept2026.NLayerArch.Domain.Features.CustomerFeature;

namespace Sept2026.NLayerArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController()
        {
            _customerService = new CustomerService();
        }

        // https://localhost:3000/api/customer
        [HttpGet]
        public async Task<IActionResult> CustomerList()
        {
            var response = await _customerService.CustomerList();
            return Ok(response);
        }
    }
}
