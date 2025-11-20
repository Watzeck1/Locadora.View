using Locadora.Controller;
using Locadora.Models;
using Microsoft.Data.SqlClient;
using Utils;


Cliente cliente = new Cliente("Novo Cliente 3", "novo2email@email.com");
//Documento documento = new Documento(1, "CPF", "47998764813", new DateOnly(2025, 3, 10), new DateOnly(2033, 3, 10));

//Console.WriteLine(cliente);



//Console.WriteLine(documento);

//var connectionString = ConnectionDB.GetConnectionString(); estava aqui antes de criar ClienteController

var clienteController  = new ClienteController();

//try
//{

//    clienteController.AdicionarCliente(cliente);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
//try
//{


//    var clientes = clienteController.ListarTodosClientes();

//    foreach (var clientedaLista in clientes)
//    {
//        Console.WriteLine(clientedaLista);
//    }
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

clienteController.AtualizarTelefoneCliente("99999-856", "novo@email.com");
Console.WriteLine(clienteController.ObterClientePorEmail("novo@email.com"));

//fazer o delete por id

//utilizar using