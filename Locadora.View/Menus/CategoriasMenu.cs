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
    public class CategoriasMenu
    {
        public void MenuCategoria()
        {
            CategoriaController categoriaController = new CategoriaController();

            do
            {
                Console.Clear();

                Console.WriteLine(" === CATEGORIA ===          ");
                Console.WriteLine(" [1]- Adicionar Categoria   ");
                Console.WriteLine(" [2]- Exibir Categoria      ");
                Console.WriteLine(" [3]- Deletar Categoria     ");
                Console.WriteLine(" [4]- Voltar                ");

                Console.WriteLine("Escolha uma opção:");
                int opcao = int.Parse(Console.ReadLine()!);

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite o nome da categoria: ");
                        string cat1 = Console.ReadLine()!;

                        Console.WriteLine("Digite o valor da diaria:");
                        decimal val1 = decimal.Parse(Console.ReadLine()!);

                        Console.WriteLine("Digite a descrição:");
                        string desc1 = Console.ReadLine()!;

                        try
                        {
                            var categoria = new Categoria(cat1, val1, desc1);
                            categoriaController.AdicionarCategoria(categoria);
                            
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case 2:
                        Console.WriteLine("Digite o Id da categoria:");
                        int id2 = int.Parse(Console.ReadLine()!);

                        try
                        {
                            var catEncontrada2 = categoriaController.BuscarNomeCategoriaPorId(id2);
                            if(catEncontrada2 is null)
                            {
                                throw new Exception("Categoria não encontrada!");
                            }
                            Console.WriteLine(catEncontrada2);
                            Console.ReadKey();

                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case 3:

                        try
                        {
                            Console.WriteLine("Digite o id da categoria!");
                            int id = int.Parse(Console.ReadLine());

                            var categoriaEncontrado = categoriaController.BuscarNomeCategoriaPorId(id);

                            if (categoriaEncontrado is null)
                                throw new Exception("Categoria não encontrada!");

                            categoriaController.DeletarCategoriaPorId(id);
                            Console.ReadKey() ;
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Operação invalida!");
                        break;
                }
            }
            while (true);
        }

    }

}
