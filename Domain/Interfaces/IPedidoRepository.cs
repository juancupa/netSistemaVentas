using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IPedidoRepository
{
    Task<List<Pedido>> GetAll();
    Task<Pedido?> GetById(int id);
    Task Add(Pedido pedido);
    Task Update(Pedido pedido);
    Task Delete(int id);

}
