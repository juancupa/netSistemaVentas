using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class DetallePedidoRepository :IDetallePedidoRepository
{
    private readonly SalesDbContext _context;

    public DetallePedidoRepository(SalesDbContext context)
    {
        _context = context;
    }



    public async Task Add(DetallePedido detallePedido)
    {
        await _context.DetallePedidos.AddAsync(detallePedido);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var dato= await _context.DetallePedidos.FindAsync(id);
        if (dato != null)
        {
            _context.DetallePedidos.Remove(dato);
            await _context.SaveChangesAsync();
        }
        
    }

    public async Task<List<DetallePedido>> GetAll()
    {
        return  _context.DetallePedidos.ToList();
    }

    public async Task<DetallePedido?> GetById(int id)
    {
        return await _context.DetallePedidos.FindAsync(id);
    }

    public async Task Update(DetallePedido detallePedido)
    {
        _context.DetallePedidos.Update(detallePedido);
        await _context.SaveChangesAsync();

    }
}
