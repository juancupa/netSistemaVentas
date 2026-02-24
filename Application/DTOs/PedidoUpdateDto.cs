using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs;

public class PedidoUpdateDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public List<PedidoItemDto> Items { get; set; }
}
