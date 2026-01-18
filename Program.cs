using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace Projeto2;

public class Program {
    public static void Main()
    {

        Console.WriteLine("-------CRIAÇÃO DO PERSONAGEM--------");

        Console.WriteLine("Nome: ");
        string name = Console.ReadLine();
        Console.WriteLine("\nDIGITE O PODER ELEMENTAL QUE VOCÊ QUER: FOGO -- GELO -- VENTO -- ELETRICO ");
        string power = Console.ReadLine();

        Console.WriteLine("Jogo Iniciado...");
        Console.WriteLine("Carregado!! você spawnou na masmorra;  escolha a porta certa dentre as 3 e passara de fase!");
        Console.WriteLine("\nStatus:  vida 100   exp 0  nivel 1");

        Console.WriteLine("Qual porta você quer escolhe:  1  2  3?");
        int question = Convert.ToInt32( Console.ReadLine() );

        if (question == 1) {

            Console.WriteLine(" VOCÊ ACHA UM BÁU E ABRE, MAS ERA UM MIMIC");
            Console.WriteLine("VOCÊ MORREU!");

        }

        if (question == 2 && (power == "GELO" || power == "gelo")) {

            Console.WriteLine("UM OGRO APARECE MAIS VOCÊ O CONGELA FACILMENTE E O DERROTA");
            Console.WriteLine("VOCÊ GANHOU 100 DE XP POR DERROTAR UM OGRO");
            Console.WriteLine("você upou de level!!:  exp 100  nivel 2");

        }


        if (question == 2 && (power == "FOGO" || power == "fogo")) {

            Console.WriteLine("UM OGRO APARECE MAS SEUS PODERES DE FOGO NÃO SURGEM EFEITOS NELE");
            Console.WriteLine("VOCÊ MORREU!");

        }
          

        if (question == 2 && (power == "VENTO" || power == "vento")) {

            Console.WriteLine("UM OGRO APARECE MAS VOCÊ SO CONSEGUE FAZER PEGUENOS CORTES DE VENTO NELE");
            Console.WriteLine("VOCÊ MORREU!");

        }
             

         if (question == 2 && (power == "ELETRICO" || power == "eletrico")) { 

            Console.WriteLine("UM OGRO APARECE MAS VOCÊ SO CAUSA UM CHOQUINHO NELE");
            Console.WriteLine("VOCÊ MORREU!");

            }
                     
        
        
         if (question == 3) {

            Console.WriteLine("BARABENS!!!");
            Console.WriteLine("VOCÊ SAI DA MASMORRA");

            }


        }
}