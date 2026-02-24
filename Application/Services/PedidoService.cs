using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;


namespace Application.Services;

public class PedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IClienteRepository _clienteRepository;

    public PedidoService(IClienteRepository clienteRepository, IProductoRepository productoRepository = null, IPedidoRepository pedidoRepository = null)
    {
        _clienteRepository = clienteRepository;
        _productoRepository = productoRepository;
        _pedidoRepository = pedidoRepository;
    }

    public async Task Crearpedido(CrearPedidoDto dto) {

        var cliente = await _clienteRepository.GetById(dto.ClienteId);

        var pedido = new Pedido
        {

            ClienteId = dto.ClienteId,
            Fecha = DateTime.Now,
            Detalles = new List<DetallePedido>()
        };

        decimal totalPedido = 0;


        foreach (var item in dto.Items)
        {

            var producto = await _productoRepository.GetByIdAsync(item.ProductoId);


            var detalle = new DetallePedido
            {

                ProductoId = producto.Id,
                Cantidad = item.Cantidad,
                PrecioUnitario = producto.Precio

            };

            totalPedido += producto.Precio * item.Cantidad;
            pedido.Detalles.Add(detalle);
        }

        pedido.Total = totalPedido;

        await _pedidoRepository.Add(pedido);

        
    }

    public async Task<List<PedidoResponseDto>> GetAll() {

        var pedido =await _pedidoRepository.GetAll();

        return pedido.Select(p => new PedidoResponseDto
        { 
            Id = p.Id,
            Cliente = p.Cliente.Nombre,
            Fecha = p.Fecha,
            Total = p.Total,
            Items= p.Detalles.Select(d => new PedidoItemDto
            { 
                Producto= d.Producto.Nombre,
                Cantidad= d.Cantidad,
                PrecioUnitario= d.PrecioUnitario
            }).ToList()

        }).ToList();





        /*
            var pedidos = await _pedidoRepository.GetAll();
            return pedidos.Select(p => new PedidoResponseDto
            {
                Id = p.Id,
                Fecha = p.Fecha,
                Total = p.Total,
                Items = p.Detalles.Select(d => new DetalleResponseDto
                {
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad,
                    Precio = d.PrecioUnitario,
                    Subtotal= d.Total
                }).ToList()

            })
                .ToList();*/

       // return null;
    }

    public async Task<PedidoResponseDto> GetById(int id) {
        
        var p = await _pedidoRepository.GetById(id);
        if (p == null) return null;

        return new PedidoResponseDto
        {
            Id = p.Id,
            Cliente = p.Cliente.Nombre,
            Fecha = p.Fecha,
            Total = p.Total,
            Items = p.Detalles.Select(d => new PedidoItemDto
            {
                Producto = d.Producto.Nombre,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario
            }).ToList()

        };
    }


    public async Task Update(PedidoUpdateDto updateDto) { 
    
        var pedido = await _pedidoRepository.GetById(updateDto.Id);
        if (pedido == null) throw new Exception("Pedido no encontrado");

        pedido.ClienteId = updateDto.ClienteId;
        pedido.Detalles.Clear();

        decimal totalPedido = 0;

        foreach (var item in updateDto.Items)
        { 
            var producto = await _productoRepository.GetByIdAsync(item.ProductoId);

            var detalle = new DetallePedido
            {
                ProductoId = producto.Id,
                Cantidad = item.Cantidad,
                PrecioUnitario = producto.Precio
            };
            
            totalPedido += producto.Precio * item.Cantidad;
            pedido.Detalles.Add(detalle);
        }

        pedido.Total = totalPedido;

        await _pedidoRepository.Update(pedido);


    }

    public async Task Delete(int id) { 
    
        await _pedidoRepository.Delete(id);

    }

}
