using ITI.Project.Core.DTOs.Department;
using ITI.Project.Core.DTOs.Students;
using ITI.Project.Core.Services.Contract;
using ITI.Project.Service.Services.Students;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITI.Project.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentServices _departmentServices;

        public DepartmentController(IDepartmentServices departmentServices)
        {
            _departmentServices = departmentServices;
        }
        [Authorize]
        [HttpGet]
        public IActionResult GetAll()
        {
            var res = _departmentServices.GetAllDepartment();
            return Ok(res);
        }
        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            var res = _departmentServices.GetDepartmentById(id);
            return Ok(res);
        }
        [HttpPost]
        public IActionResult Add(DepartmentDto departmentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _departmentServices.Add(departmentDto);
            return Ok("department created");
        }
        [HttpPut]
        public IActionResult Update(DepartmentDto departmentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _departmentServices.Update(departmentDto);
            return Ok("Updated successfuly");
        }
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var dept = _departmentServices.GetDepartmentById(id);
            if (dept == null)
            {
                return NotFound();
            }

            _departmentServices.Delete(id);
            return Ok();
        }
    }
}
