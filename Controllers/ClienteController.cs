using Aula05.Entities;
using Aula05.Enums;
using Aula05.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula05.Controllers
{
    public class ClienteController
    {
        private readonly IClienteRepository clienteRepository;

        public ClienteController(IClienteRepository clienteRepository)
        {
            this.clienteRepository = clienteRepository; 
        }

        public void ExportarCliente()
        {
            var cliente = new Cliente();

            cliente.Id = Guid.NewGuid();
            cliente.Nome = "Giorgian de Arrascaeta";
            cliente.Cpf = "075.462.080-84";
            cliente.Sexo = Sexo.Masculino;
            cliente.EstadoCivil = EstadoCivil.Solteiro;

            clienteRepository.Exportar(cliente);
        }
    }
}
