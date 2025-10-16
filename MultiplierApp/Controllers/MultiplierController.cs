using Microsoft.AspNetCore.Mvc;

namespace MultiplierApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MultiplierController : ControllerBase
    {
        private readonly ILogger<MultiplierController> _logger;

		public MultiplierController( ILogger<MultiplierController> logger)
        {
            _logger = logger;
        }

        [HttpPost(Name = "Compute")]
        public MultiplyResult Compute( [FromBody] float input )
        {
            return new MultiplyResult { output = input * 2.0f };
		}
    }
}
