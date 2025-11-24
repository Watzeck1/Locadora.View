using Locadora.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.View.Menus
{
    public class VeiculoMenu
    {
        public void MenuVeiculo()
        {
            VeiculoController veiculoController = new VeiculoController();

            do
            {
                Console.Clear();

                Console.WriteLine(" === MENU VEICULO ===            ");
                Console.WriteLine(" [1]- Adicionar Veiculo          ");
                Console.WriteLine(" [2]- Listar todos os Veiculos   ");
                Console.WriteLine(" [3]- Exibir Veiculo             ");
                Console.WriteLine(" [4]- Atualizar Veiculo          ");
                Console.WriteLine(" [5]- Deletar Veiculo            ");
                Console.WriteLine(" [6]- Voltar                     ");

                Console.WriteLine("Escolha uma opção:");
                int opcao = int.Parse(Console.ReadLine()!);

                switch(opcao)
                {
                    case 1:
                        //Console.WriteLine("Digite o Id da categoria: ");
                        //int idCat1 = int.Parse(Console.ReadLine()!);

                        //Console.WriteLine("Digite a placa do veiculo no formato: XXX-0000");
                        //string plac1 = Console.ReadLine()!;

                        //Console.WriteLine("Digite a marca do veiculo: ");
                        //string marc1 = Console.ReadLine()!;

                        //Console.WriteLine("Digite o modelo do veiculo: ");
                        //string model1 = Console.ReadLine()!;

                        //Console.WriteLine("Digite o ano do veiculo: ");
                        //int ano1 = int.Parse(Console.ReadLine()!);



                        //    var veiculo = new Veiculo(1, "XYZ-9876", "Chevrolet", "S10", 2025, EStatusVeiculo.Reservado.ToString());
                        //    veiculoControler.AdicionarVeiculo(veiculo);

                        break;
                    case 2:
                        break;
                    case 3:
                            break;
                    case 4:
                        break;
                    case 5:
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("Operação Invalida!");
                        break;  

                }
            }
            while (true);
        }
    }
}
