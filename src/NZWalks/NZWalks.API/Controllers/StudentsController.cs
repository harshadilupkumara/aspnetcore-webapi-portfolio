using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
    // https://localhost:portnumber/api/students
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        [HttpGet(Name ="GetAllStudents")]
        public IActionResult Get()
        {
            string[] studentNames = new string[] {"Harsha","Viraj","Hasanlee","Chinthika"};
            return Ok(studentNames);
        }


    }
}
