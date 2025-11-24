
using Locadora.Controller;
using Locadora.Models;
using Locadora.Models.Enums;
using Locadora.View.Menus;

//Criando cliente e documento para inserir no banco
Cliente cliente = new Cliente("Cliente6", "Jean@yahol.com");
Documento documento = new Documento("CPF", "1234567890", new DateOnly(2026, 1, 1), new DateOnly(2032, 3, 1));

// Console.WriteLine(cliente);
//Console.WriteLine(documento); //print do documento para visualizaçao

var clienteController = new ClienteController(); // instancia do objeto para poder chamar o metodo adicionar

//try//nao quebra mais o programa, so mostra o erro na tela
//{
//    clienteController.AdicionarCliente(cliente,documento);
//}
//catch (Exception ex)            
//{
//    Console.WriteLine(ex.Message);             INSERT CLIENTE, COMENT PARA NAO FICAR INSERINDO
//}


//try
//{

//    var listadeClientes = clienteController.ListarTodosClientes(); //listaClientes guarda a referencia da posiçao da lista ele nao é a lista

//    foreach (var clientedalista in listadeClientes)
//    {
//        Console.WriteLine(clientedalista);
//    }
//                             // Read all, COMENT PARA NAO PRINTAR NA TELA TEDA VEZ
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}


//try
//{

//    clienteController.AtualizarTelefonecliente("99999-9999", "i@i.com");
//    Console.WriteLine(clienteController.BuscaClientePorEmail("i@i.com"));
//}
//catch(Exception ex)
//{                                                UPDATE COMENT PARA NAO FICAR ATUALIZANDO
//    Console.WriteLine(ex.Message);
//}


//try
//{
//    clienteController.DeletarClientePorEmail("i@i.com");
//}
//catch(Exception ex)                                DELETE COMENT PARA NAO FICAR DELETANDO
//{
//    Console.WriteLine(ex.Message);
//}


//try
//{
//    clienteController.AtualizarDocumentoCliente("x@x.com", documento);
//    Console.WriteLine(clienteController.BuscaClientePorEmail("x@x.com"));
//}
//catch(Exception ex)                  ATUALIZA DOCUMENTE DO CLIENTE, APENAS ACESSANDO CLIENTE
//{
//    Console.WriteLine(ex.Message);
//}


//var categoraControler = new CategoriaController(); //instancia do objeto para poder chamar o metodo

//var categoria = new Categoria("PESADO",2500.00m,"Veiculo utilitario esportivo");
//categoraControler.AdicionarCategoria(categoria);

//categoria = new Categoria("VOADOR", 1800.00m);          INSERT NOVA CATEGORIA
//categoraControler.AdicionarCategoria(categoria);



//var veiculoControler = new VeiculoController();                  //tem que transformar em string por causa do enum

//try
//{
//    var veiculo = new Veiculo(1, "XYZ-9876", "Chevrolet", "S10", 2025, EStatusVeiculo.Reservado.ToString());
//    veiculoControler.AdicionarVeiculo(veiculo);
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Erro ao criar veiculo: " + ex.Message);

//}



// Program começa aqui

MenuPrincipal principal = new MenuPrincipal();
CategoriaController controller = new CategoriaController();



principal.MenuGeral();



