using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ClienteController : ControllerBase
{
    
    private readonly ClienteService _clienteService;

    public ClienteController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }


    [HttpPost]
    public async Task<IActionResult> crear(CreateClienteDto dto) {

        await _clienteService.crear(dto);

        return Ok();

    }

    [HttpGet]
    public async Task<IActionResult> GetAll() {
        var clientes = await _clienteService.GetAll();
        return Ok(clientes);
    }
}
