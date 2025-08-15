using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Models;
using Repositories.Service;

namespace BCAS_HRMSbackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractsController : ControllerBase
    {
        private readonly tblContractsService _tblContractsService = new tblContractsService();

        [HttpGet]
        public async Task<IActionResult> GetAlltblContracts()
        {
            try
            {
                var data = await _tblContractsService.GetAll();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdtblContracts(int id)
        {
            try
            {
                var data = await _tblContractsService.GetById(id);
                if (data == null) return NoContent();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> InserttblContracts([FromBody] tblContracts tblContracts)
        {
            try
            {
                var data = await _tblContractsService.Insert(tblContracts);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdatetblContracts(int id, [FromBody] tblContracts tblContracts)
        {
            try
            {
                if (id != tblContracts.ContractID) return BadRequest("Id mismatched.");

                var data = await _tblContractsService.GetById(id);
                if (data == null) return NotFound();

                var updatedData = await _tblContractsService.Update(tblContracts);
                return Ok(updatedData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteByIdtblContracts(int id)
        {
            try
            {
                var data = await _tblContractsService.GetById(id);
                if (data == null) return NotFound();

                var deletedData = await _tblContractsService.DeleteById(id);
                return Ok(deletedData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
