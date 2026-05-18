using APBD_Cw7_s33613.DTOs;
using APBD_Cw7_s33613.Exceptions;
using APBD_Cw7_s33613.Service;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Cw7_s33613.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController(IPCService service) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.GetAllAsync(cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.GetByIdAsync(id, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreatePcDTO Pc, CancellationToken cancellationToken)
    {
        var PcCreated = await service.CreateAsync(Pc, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = PcCreated.Id }, PcCreated);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id,[FromBody]UpdatePcDto Pc,CancellationToken cancellationToken)
     {
         try
         {
             await service.UpdateAsync(id, Pc, cancellationToken);
             return NoContent();
         }
         catch (NotFoundException e)
         {
             return NotFound(e.Message);
         }
     }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}
