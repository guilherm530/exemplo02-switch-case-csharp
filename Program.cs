using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1º Passo - Declarar variaveis
            string cor;

            //2º Passso - Entrada
            Console.Write("Digite uma cor em inglês: ");
            cor = Console.ReadLine().ToUpper();

            switch (cor) 
            {

                case "GREEN":
                    Console.Write("A cor digitada em PT-BR é verde");
                break;

                case "BLUE":
                    Console.Write("A cor digitada em PT-BR é AZUL");
                 break;

                case "RED":
                    Console.Write("A cor digitada em PT-BR é VERMELHO");
                    break;

                case "YELLOW":
                    Console.Write("A cor digitada em PT-BR é AMARELO");
                    break;

                default:
                    Console.Write("Você digitou  a cor errada");
                    break;




            }




        }
    }
}
