using Aula05.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula05.Interfaces
{
    public interface IClienteRepository
    {
        void Exportar(Cliente cliente);
    }
}
