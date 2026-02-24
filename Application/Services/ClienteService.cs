using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task crear(CreateClienteDto dto) { 
    
        var Cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Email = dto.Email
        };

        await _clienteRepository.Add(Cliente);
    }

    public async Task<List<ClienteResponseDto>> GetAll() { 
    
        var clientes = await _clienteRepository.GetAll();
        return clientes.Select(c => new ClienteResponseDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Email = c.Email,
            Pedidos = c.Pedidos.SelectMany(p => p.Detalles)

        .Select(d => new PedidoItemDto
        {
            ProductoId = d.ProductoId,
            Producto = d.Producto.Nombre,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario
        }).ToList()
        }).ToList();


}

}
