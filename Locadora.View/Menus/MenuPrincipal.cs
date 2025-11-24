using Locadora.Controller;
using Locadora.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Locadora.View.Menus
{
    public class MenuPrincipal
    {
        public void MenuGeral()
        {
            ClientesMenu clientesMenu = new ClientesMenu();
            CategoriasMenu categoriasMenu = new CategoriasMenu();

            do
            {
                    Console.Clear();
                Console.WriteLine("=== MENU PRINCIPAL ===\n");
                Console.WriteLine("1- Clientes             ");
                Console.WriteLine("2- Categorias           ");
                Console.WriteLine("3- Veiculos             ");
                Console.WriteLine("4- Locação              ");
                Console.WriteLine("5- Funcionarios         ");
                Console.WriteLine("6- Sair                 ");

            
                Console.WriteLine("Escolha a opção:");
                int opcao = int.Parse(Console.ReadLine()!);

                switch (opcao)
                {
                    case 1:
                        clientesMenu.MenuClientes();
                        break;
                    case 2:
                        categoriasMenu.MenuCategoria();
                        break;
                    case 3:

                        break;
                    case 4:

                        break;
                    case 5:

                        break;
                    case 6:
                        Console.WriteLine("Saindo...");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Operação Invalida!");
                        break;
                }


            } while (true);

        }




    }
}
