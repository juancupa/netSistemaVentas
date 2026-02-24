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

public class PedidoRepository : IPedidoRepository
{

    private readonly SalesDbContext _contex;

    public PedidoRepository(SalesDbContext contex)
    {
        _contex = contex;
    }



    public async Task Add(Pedido pedido)
    {
        await _contex.Pedidos.AddAsync(pedido);
        await _contex.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
     var dat=_contex.Pedidos.Find(id);
        if (dat != null)
        {
            _contex.Pedidos.Remove(dat);
        await _contex.SaveChangesAsync();
        }
        
    }

    public async Task<List<Pedido>> GetAll()
    {
        return _contex.Pedidos
                .Include(p =>p.Cliente)
                .Include(p=>p.Detalles)
                    .ThenInclude(d=>d.Producto)
                .ToList();

    }

    public async Task<Pedido?> GetById(int id)
    {
        return await _contex.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task Update(Pedido pedido)
    {
        
        _contex.Pedidos.Update(pedido);
        await _contex.SaveChangesAsync();

    }
}

