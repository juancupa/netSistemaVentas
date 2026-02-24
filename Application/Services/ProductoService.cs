using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;


namespace Application.Services;

public class ProductoService
{

    private readonly IProductoRepository _productoRepository;

    public ProductoService(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }


    public async Task<IEnumerable<ProductoDto>> GetAll()
    {
        var productos = await _productoRepository.GetAllAsync();
        return productos.Select(p => new ProductoDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Precio = p.Precio
        }
        );
    }
    public async Task<ProductoDto> GetById(int id) {

        var producto = await _productoRepository.GetByIdAsync(id);

        if (producto == null) return null;

        return new ProductoDto
        {

            Id = producto.Id,
            Nombre = producto.Nombre,
            Precio = producto.Precio
        };
    }

    public async Task crear(CrearProductoDto dto) {

        var producto = new Producto { 
           
            Nombre = dto.Nombre,
            Precio = dto.Precio
            };

        await _productoRepository.AddAsync(producto);
    }

    public async Task<bool> actualizar(int id, CrearProductoDto dto) { 
    
        var producto =await _productoRepository.GetByIdAsync(id);

        if (producto == null) return false;

        producto.Nombre = dto.Nombre;
        producto.Precio = dto.Precio;

        await _productoRepository.UpdateAsync(producto);

        return true;
    }

    public async Task<bool> eliminar(int id) { 
    
    var producto = await _productoRepository.GetByIdAsync(id);
        if (producto == null) return false;
        await _productoRepository.DeleteAsync(producto);
        return true;
    }

}
