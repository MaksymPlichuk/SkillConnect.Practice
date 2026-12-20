using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Services;

namespace SkillConnect.Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IOperationService _first;
        private readonly IOperationService _second;
        private readonly IProjectService _service;

        public TestController(IOperationService first, IOperationService second, IProjectService service)
        {
            _first = first;
            _second = second;
            _service = service;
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
