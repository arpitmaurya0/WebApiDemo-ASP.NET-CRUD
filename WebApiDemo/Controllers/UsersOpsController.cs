using Microsoft.AspNetCore.Mvc;
using MyData.Intereface;
using MyData.Models;

namespace WebApiDemo.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UsersOpsController : ControllerBase
    {
        public readonly IUsers _service;

        public UsersOpsController(IUsers service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> UsersData()
        {
            var res = await _service.GetAllUsers();
            return Ok(res);
        }

        // Create
        [HttpPost]
        public async Task<IActionResult> AddUsers([FromBody] Users data)
        {
            if (data == null)
            {
                return BadRequest("invallid USer data");
            }
            await _service.AddUsers(data);
            return Ok("User Added Successfully");
        }

        //Read by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id) { 
            var res = await _service.GetUserById(id);
            if(res == null)
            {
                return NotFound("User Not Found");
            }
            return Ok(res);
        }

        //Update
        [HttpPut("{id}")]
        public async Task<IActionResult> EditUser(int id, [FromBody] Users data)
        {
            if(id != data.ID)
            {
                return BadRequest("Id mismatched");
            }
            var existingUser = await _service.GetUserById(id);

            if(existingUser ==  null)
            {
                return NotFound("User not found");
            }
            await _service.EditUser(data);
            return Ok("User Updated Successfully");
        }

        //Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var res = await _service.GetUserById(id);
            if(res  != null)
            {
                await _service.DeleteUser(id);
                return Ok("User Deleted");
            }
            return NotFound("User NOt found");
        }
    }
}
