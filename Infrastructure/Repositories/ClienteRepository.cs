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

public class ClienteRepository : IClienteRepository
{

    private readonly SalesDbContext _context;

    public ClienteRepository(SalesDbContext context)
    {
        _context = context;
    }



    public async Task Add(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var dato= await _context.Clientes.FindAsync(id);
        if (dato != null)
        {
            _context.Clientes.Remove(dato);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Cliente>> GetAll()
    {
       
        return _context.Clientes
                     .Include(c => c.Pedidos)
                        .ThenInclude(p=>p.Detalles)
                              .ThenInclude(d=>d.Producto)
                     .ToList();

    }

    public async Task<Cliente?> GetById(int id)
    {
        return await _context.Clientes.FindAsync(id);

    }

    public async Task Update(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }
}
