using Aula05.Entities;
using Aula05.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Aula05.Repositories
{
    public class ClienteRepositoryXml : IClienteRepository
    {
        public void Exportar(Cliente cliente)
        {
            var xml = new XmlSerializer(cliente.GetType());

            using (var streamWrite = new StreamWriter($"C:\\Users\\USER\\Desktop\\CursoDotNet\\COTI.Informatica\\Aula05\\{cliente.Nome}.xml"))
            {
                xml.Serialize(streamWrite, cliente);
            }
        }
    }
}
