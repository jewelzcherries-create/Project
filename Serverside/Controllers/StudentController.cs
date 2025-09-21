using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Serverside.Models;
using Serverside.Services;

namespace Serverside.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentServices _studentServices;
        public StudentController(StudentServices studentservices)
        {
            _studentServices = studentservices;
        }
        [HttpGet("getallstudent")]
        public async Task<IActionResult> Getallstudent()
        {
            var student = await _studentServices.GetAllStudent();
            return Ok(student);
        }

        [HttpPost("addstudent")]
        public async Task<IActionResult> AddStudent([FromBody] Studentclass student)
        {
            try
            {
                var result = await _studentServices.Addstudent(student);
                if (result)
                {
                    return Ok(new { message = "student add succesfully" });

                }
                return BadRequest(new { message = "Failed to add student" });



            }
            catch (Exception ex)
            {

                //throw;
            }
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Studentclass student)
        {
            try
            {
                var result = await _studentServices.UpdateStudent(id, student);
                if (result)
                {
                    return Ok(new { message = "student Update successfully" });
                }
                return BadRequest();


            }
            catch (Exception ex)
            {

                //throw;
            }
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletestudent(int id)
        {
            var result = await _studentServices.Deletestudent(id);
           if (result)
           {
             return Ok(new { message = "student Delete successfully" });
           }
            return Ok();
        }

    }
}
