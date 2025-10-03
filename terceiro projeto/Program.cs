using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace terceiro_projeto
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string opcao;
            do
            {
                Console.WriteLine("Digite C para cadastrar um usuario e S para sair:");
                opcao = Console.ReadKey(true).KeyChar.ToString().ToLower();
                if (opcao == "c")
                {
                    Console.WriteLine("Digite o seu nome completo");
                    string nome = Console.ReadLine();

                    Console.WriteLine("Digite a sua idade:");
                    int idade = Convert.ToUInt16(Console.ReadLine());

                    Console.WriteLine("Pressione M para masculino e F para feminino:");
                    char sexo = Console.ReadKey(true).KeyChar;

                    Console.WriteLine("Digite sua data de nascimento no formato dd/mm/aaaa:");
                    DateTime dataNascimento = Convert.ToDateTime(Console.ReadLine());

                    Console.WriteLine("DIgite o nome da sua rua:");
                    string rua = Console.ReadLine();

                    Console.WriteLine("Digite o numero da sua casa:");
                    int numeroCasa = Convert.ToUInt16(Console.ReadLine());
                    Console.Clear();
                }
                else if (opcao == "s") 
                {
                    Console.WriteLine("Saindo do sistema");
                }
                else
                {
                    Console.WriteLine("Opcao invalida");
                }

            } while(opcao !="s");
            Console.WriteLine("Fim do programa");

        }
    }
}
