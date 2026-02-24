using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;


[ApiController]
[Route("api/[Controller]")]
public class ProductoController : ControllerBase
{

    private readonly ProductoService _productoService;

    public ProductoController(ProductoService productoService)
    {
        _productoService = productoService;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll() {

        var response = await _productoService.GetAll();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) { 
    
    var producto = await _productoService.GetById(id);
        if (producto == null) 
            
            return NotFound();

        return Ok(producto);
    }

    [HttpPost]
    public async Task<IActionResult> crear(CrearProductoDto dto) { 
    
        await _productoService.crear(dto);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> update(int id, CrearProductoDto dto) {

        var update = await _productoService.actualizar(id, dto);
        if(!update)
            return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> eliminar(int id) { 
    
        var delete = await _productoService.eliminar(id);

        if (!delete)
            return NotFound();
        return NoContent();
    }





}
