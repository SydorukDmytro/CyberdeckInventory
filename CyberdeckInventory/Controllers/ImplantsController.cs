using CyberdeckInventory.Dto;
using CyberdeckInventory.Extensions.Mappers;
using CyberdeckInventory.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CyberdeckInventory.Controllers
{
    [ApiController]
    [Route("implants")]
    public class ImplantsController : ControllerBase
    {
        private readonly IImplantService _implantService;
        public ImplantsController(IImplantService implantService)
        {
            _implantService = implantService;
        }

        [HttpPost]
        public ActionResult<ImplantDto> Add([FromBody] CreateImplantDto dto)
        {
            try
            {
                var created = _implantService.AddImplant(dto.ToEntity());
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDto());
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:guid}")]
        public ActionResult<ImplantDto> GetById(Guid id)
        {
            var implant = _implantService.GetById(id);
            return implant == null ? NotFound() : Ok(implant.ToDto());
        }

        [HttpGet]
        public ActionResult<IEnumerable<ImplantDto>> GetAvailable([FromQuery] string? key)
        {
            var implants = _implantService.GetAvailableImplants(key)
                .Select(i => i.ToDto())
                .ToList();
            return Ok(implants);
        }

        [HttpGet("sorted")]
        public ActionResult<IEnumerable<ImplantDto>> GetSorted([FromQuery] [Required] string type, [FromQuery] bool isAsc = false)
        {
            try
            {
                var sorted = _implantService.GetSortedBy(type, isAsc).Select(i => i.ToDto()).ToList();
                return Ok(sorted);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:guid}/buy")]
        public ActionResult Buy(Guid id)
        {
            if(_implantService.BuyImplant(id))
                return NoContent();
            return NotFound();
        }

    }
}
