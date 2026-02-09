
using Aula05.Controllers;
using Aula05.Repositories;

namespace Aula05;

public class Program
{
    public static void Main()
    {
		try
		{
            Console.WriteLine(" ~ EXPORTAÇÃO DE CLIENTES ~");
            Console.WriteLine("1. Exportar em XML");
            Console.WriteLine("1. Exportar em JSON");
            Console.Write("Sua opção: ");

            var opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                var clienteController = new ClienteController(new ClienteRepositoryXml());

                clienteController.ExportarCliente();

                Console.WriteLine("\nArquivo XML gerado com sucesso.");
            }
            else if (opcao == 2)
            {
                var clienteController = new ClienteController(new ClienteRepositoryJson()); 

                clienteController.ExportarCliente();

                Console.WriteLine("\nArquivo JSON gerado com sucesso.");
            }
            else
            {
                Console.WriteLine("Opção inválida. ");
            }
        }
		catch (Exception e)
		{
            Console.WriteLine($"Erro: {e.Message}");
		}
    }
}