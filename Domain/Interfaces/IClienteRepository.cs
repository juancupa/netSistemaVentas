using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> GetAll();
    Task<Cliente?> GetById(int id);
    Task Add(Cliente cliente);
    Task Update(Cliente cliente);
    Task Delete(int id);
}
