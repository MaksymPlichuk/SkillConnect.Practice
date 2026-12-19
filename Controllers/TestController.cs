using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillConnect.Practice.Services;

namespace SkillConnect.Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IOperationService _first;
        private readonly IOperationService _second;

        public TestController(IOperationService first, IOperationService second)
        {
            _first = first;
            _second = second;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                First = _first.Id,
                Second = _second.Id,
                SameInstance = ReferenceEquals(_first, _second)
            });
        }
    }
}
