using ITI.Project.Core.DTOs.Students;
using ITI.Project.Core.Services.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITI.Project.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentServices _studentServices;

        public StudentController(IStudentServices studentServices)
        {
            _studentServices = studentServices;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
          var res = _studentServices.GetAllStudent();
            return Ok(res);
        }

        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
         var res =   _studentServices.GetStudentById(id);
            return Ok(res);
        }

        [EnableCors("ProductionPolicy")]
        [HttpGet("Production/{id:int}")]
        public IActionResult GetForProduction(int id)
        {
            var res = _studentServices.GetStudentById(id);
            return Ok(res);
        }

        [HttpPost]

        public IActionResult Add( StudentDto studentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _studentServices.Add(studentDto);
            return Ok("Student created");
        }
        [HttpPut]
        public IActionResult Update ( StudentDto studentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _studentServices.Update(studentDto);
            return Ok("Updated successfuly");
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var student = _studentServices.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }

            _studentServices.Delete(id); 
            return Ok();
        }

    }
}
