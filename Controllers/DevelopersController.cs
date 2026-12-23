using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillConnect.Practice.Services;

namespace SkillConnect.Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevelopersController : ControllerBase
    {
        private readonly ProjectService _service;
        public DevelopersController(ProjectService service)
        {
            _service = service;
        }


    }
}
