using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.UsersDTO;
using Models.Models;
using Repositories.Service;
using Repositories.Services;

namespace BcasHRMS_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly tblUsersService _tbluserService = new tblUsersService();

        [HttpGet]
        public async Task<IActionResult> GetAlltblUser()
        {
            try
            {
                var data = await _tbluserService.GetAll();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByUserId(int id)
        {
            try
            {
                var data = await _tbluserService.GetByIdWithRoles(id);
                if (data == null) return NoContent();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertUser([FromBody] UserInsertDTO userDTO)
        {
            try
            {
                var currentUser = await _tbluserService.GetByUsername(userDTO.Username);
                if (currentUser != null)
                {
                    throw new Exception("Username exists, please create a new one.");
                }
                var newUser = await _tbluserService.Insert(userDTO);
                return Ok(newUser);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdatetblUsers(int id, [FromBody] tblUsers tblUsers)
        {
            try
            {
                if (id != tblUsers.UserId) return BadRequest("Id mismatched.");

                var data = await _tbluserService.GetById(id);
                if (data == null) return NotFound();

                var updatedData = await _tbluserService.Update(tblUsers);
                return Ok(updatedData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteByIdtblUsers(int id)
        {
            try
            {
                var data = await _tbluserService.GetById(id);
                if (data == null) return NotFound();

                var deletedData = await _tbluserService.DeleteById(id);
                return Ok(deletedData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
