using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{

    private readonly SalesDbContext _context;

    public ProductoRepository(SalesDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Producto producto)
    {
       await _context.Productos.AddAsync(producto);
         await _context.SaveChangesAsync();
    }

    public Task DeleteAsync(Producto producto)
    {
        _context.Productos.Remove(producto);
        return _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Producto>> GetAllAsync()
    {
       return  await _context.Productos.ToListAsync();
    }

    public async Task<Producto?> GetByIdAsync(int id)
    {
       return await _context.Productos.FindAsync(id);
    }

    public async Task UpdateAsync(Producto producto)
    {
        _context.Productos.Update(producto);
        await _context.SaveChangesAsync();
    }
}
