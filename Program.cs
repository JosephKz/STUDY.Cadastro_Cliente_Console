using System;
using Clientes;
using System.Threading.Tasks;

namespace Clientes
{
    public class Program
    {
        public static async Task Main()
        {
            List<Informacoes> clientesCadastro = new List<Informacoes>();

            string res = "";
            while (res.ToLower() != "n")
            {
                Informacoes usuario = new Informacoes();
                Console.Write("Iniciando cadastro de cliente. Por favor aguarde!");
                for (int i = 0; i < 3; i++)
                {
                    Console.Write('.');
                    await Task.Delay(890);
                }
                Console.WriteLine();
                Console.Write("Nome: ");
                usuario.nome = Console.ReadLine();
                Console.Write("Idade: ");
                usuario.idade = int.Parse(Console.ReadLine()!);
                Console.Write("Rua: ");
                usuario.rua = Console.ReadLine();
                Console.Write("Bairro: ");
                usuario.bairro = Console.ReadLine();

                while (true)
                {
                    Console.Write("Numero: ");
                    string? entrada = Console.ReadLine();

                    if (int.TryParse(entrada, out usuario.numero))
                        break;
                    Console.SetCursorPosition(0, Console.CursorTop - 1);
                    Console.Write(new string(' ', Console.WindowWidth));
                    Console.SetCursorPosition(0, Console.CursorTop);
                }

                Console.WriteLine("Telefone: ");
                usuario.telefone = Console.ReadLine();
                Console.Write("Trabalho atual [opcional]: ");
                usuario.TrabalhoAtual = Console.ReadLine();

                Console.Write("Aperte Enter para salvar.");
                Console.ReadLine();

                clientesCadastro.Add(usuario);

                Console.Write("Deseja cadastrar outro cliente? [S/N]");
                res = Console.ReadLine()!;
            }
           
        }
    }

    public class Informacoes
    {
        public string? nome;
        public int idade;

        public string? rua;
        public string? bairro;
        public int numero;

        public string? telefone;
        public string? TrabalhoAtual;

    }
}