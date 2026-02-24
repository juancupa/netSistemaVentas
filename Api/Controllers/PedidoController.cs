using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{

    private readonly PedidoService _pedidoService;

    public PedidoController(PedidoService pedidoService)
    {
        this._pedidoService = pedidoService;
    }


    [HttpPost]
    public async Task<IActionResult> crear(CrearPedidoDto dto) {

        await _pedidoService.Crearpedido(dto);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() {

        return Ok(await _pedidoService.GetAll());
    }

    [HttpGet("/{id}")]
    public async Task<IActionResult> GetById(int id) { 
    
        return Ok(await _pedidoService.GetById(id));
    }


    [HttpPut]
    public async Task<IActionResult>update(PedidoUpdateDto dto) {
         await _pedidoService.Update(dto);
        
        return Ok();
    }


    [HttpDelete("/{id}")]
    public async Task<IActionResult> eliminar(int id) { 
    
        await _pedidoService.Delete(id);
        return Ok();
    }
}
