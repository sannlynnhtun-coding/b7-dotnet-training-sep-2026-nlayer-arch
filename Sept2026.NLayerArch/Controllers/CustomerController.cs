using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sept2026.NLayerArch.DataAccess.AppDbContextModels;
using Sept2026.NLayerArch.Domain.Features.CustomerFeature;

namespace Sept2026.NLayerArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider provider;

        public CustomerController(ICustomerService customerService, IConfiguration configuration, IServiceProvider provider)
        {
            _customerService = customerService;
            _configuration = configuration;
            this.provider = provider;
        }

        // https://localhost:3000/api/customer
        [HttpGet]
        public async Task<IActionResult> CustomerList()
        {
            //_customerService = new CustomerService(provider.GetRequiredService<AppDbContext>());

            var testingValue = _configuration.GetSection("Testing").Value;
            var response = await _customerService.CustomerList();
            return Ok(response);
        }
    }
}
