using Locadora.Controller;
using Locadora.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.View.Menus
{
    public  class ClientesMenu
    {
        ClienteController clienteControler = new ClienteController();



        public void MenuClientes()
        {
            ClienteController clienteController = new ClienteController();

            do
            {
                Console.Clear();

                Console.WriteLine(" === MENU CLIENTE ===\n           ");
                Console.WriteLine(" [1]- Cadastrar Cliente           ");
                Console.WriteLine(" [2]- Exibir Lista de Clientes    ");
                Console.WriteLine(" [3]- Exibir Cliente              ");
                Console.WriteLine(" [4]- Atualizar cliente           ");
                Console.WriteLine(" [5]- Deletar Cliente             ");
                Console.WriteLine(" [6]- Voltar                      ");


                Console.WriteLine("Escolha uma opção:");
                int opcao = int.Parse(Console.ReadLine()!);

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite o nome:");
                        string nome = Console.ReadLine()!;

                        Console.WriteLine("Digite o email:");
                        string email = Console.ReadLine()!;

                        Console.WriteLine("Deseja Cadastrar Telefone:");
                        Console.WriteLine("1- Sim");
                        Console.WriteLine("2- Não");

                        int n = int.Parse(Console.ReadLine()!);
                        string telefone = "null";
                        if (n == 1)
                        {
                            Console.WriteLine("Digite o numero de telefone:");
                            telefone = Console.ReadLine()!;
                        }


                        Cliente cliente = new Cliente(nome, email, telefone);

                        Console.WriteLine("Escolha o tipo de documento:");
                        Console.WriteLine("Digite 1- RG");
                        Console.WriteLine("Digite 2- CPF");
                        int test = int.Parse(Console.ReadLine()!);
                        string ident = null;
                        if (test == 1)
                        {
                            ident = "RG";
                        }
                        else if (test == 2)
                        {
                            ident = "CPF";
                        }

                        Console.WriteLine("Digite o numero do documento");
                        string doc = Console.ReadLine()!;

                        Console.WriteLine("Digite a Data de Emissão");
                        DateOnly dat = DateOnly.Parse(Console.ReadLine()!);

                        Console.WriteLine("Digite a Data de Validade");
                        DateOnly dat2 = DateOnly.Parse(Console.ReadLine()!);

                        Documento documento = new Documento(ident, doc, dat, dat2);
                        try
                        {
                            clienteController.AdicionarCliente(cliente, documento);
                            Console.WriteLine("Cliente cadastrado com sucesso!");
                            Console.ReadKey();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }


                        break;
                    case 2:
                        Console.Clear();
                        var listadeClientes = clienteController.ListarTodosClientes();
                        foreach (var clientedalista in listadeClientes)
                        {
                            Console.WriteLine(clientedalista);
                        }
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.WriteLine("Digite o email do cliente:");
                        string email3 = Console.ReadLine()!;
                        try
                        {
                            var clienteEncontrado3 = clienteController.BuscaClientePorEmail(email3);

                            if (clienteEncontrado3 == null)
                            {
                                Console.WriteLine("Cliente não encontrado!");
                            }
                            else
                            {
                                Console.WriteLine(clienteEncontrado3);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }


                        Console.ReadKey();

                        break;
                    case 4:
                        string tel4 = null;
                        Console.WriteLine("Digite o email do cliente:");
                        string email4 = Console.ReadLine()!;

                        var clienteEncontrado4 = clienteController.BuscaClientePorEmail(email4);

                        if (clienteEncontrado4 == null)
                        {
                            throw new Exception("Cliente não encontrado!");
                            Console.ReadKey();
                            
                        }
                        else
                        {
                            Console.WriteLine("Digite o nome telefone");
                            tel4 = Console.ReadLine()!;
                        }

                          
                        try
                        {
                            clienteController.AtualizarTelefoneCliente(tel4, email4);
                            Console.WriteLine(clienteController.BuscaClientePorEmail(email4));
                            Console.WriteLine("Cliente Atualizado!");
                            Console.ReadKey();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case 5:
                        Console.WriteLine("Digite o email do cliente:");
                        string email5 = Console.ReadLine()!;

                        var clienteEncontrado5 = clienteController.BuscaClientePorEmail(email5);

                        if (clienteEncontrado5 == null)
                        {
                            Console.WriteLine("Cliente não encontrado!");
                            Console.ReadKey();
                            return;
                        }
                        try
                        {
                            clienteController.DeletarClientePorEmail(email5);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        Console.WriteLine("Cliente Deletado!");
                        Console.ReadKey();
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("Operação Invalida!");
                        break;
                }


            } while (true);
        }
    }
}
