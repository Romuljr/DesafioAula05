using Aula05.Entities;
using Aula05.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula05.Repositories
{
    public class ClienteRepositoryJson : IClienteRepository
    {
        public void Exportar(Cliente cliente)
        {
            var json = JsonConvert.SerializeObject(cliente);

            using (var streamWriter = new StreamWriter($"C:\\Users\\USER\\Desktop\\CursoDotNet\\COTI.Informatica\\Aula05\\{cliente.Nome}.json"))
            {
                streamWriter.WriteLine(json);
            }
        }
    }
}
