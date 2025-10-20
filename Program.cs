using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_dia_da_semana
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1°-Declarar variaveis//

            int diasemana;

           //2°-entradas
            Console.WriteLine("Digite um numero de 1 a 7");
            diasemana=int.Parse(Console.ReadLine());

            //3°-Saida
            switch (diasemana)
            {

                case 1:
                    Console.WriteLine("Hoje é domingo");
                    break;

                case 2:
                    Console.WriteLine("Hoje é Segunda");
                    break;
                case 3:
                    Console.WriteLine("Hoje é Terça");
                    break;
                case 4:
                    Console.WriteLine("HOje é Quarta");
                    break;
                case 5:
                    Console.WriteLine("Hoje é quinta");
                    break;
                case 6:
                    Console.WriteLine("Hoje é sexta");
                    break;
                case 7:
                    Console.WriteLine("Hoje é Sabado");
                    break;

                default:
                    Console.WriteLine("Você deve digitar um numero de 1 a 7");
                    break;
            }

  

                

        }
    }
}
