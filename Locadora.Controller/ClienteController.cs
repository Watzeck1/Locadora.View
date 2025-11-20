using Locadora.Models;
using Microsoft.Data.SqlClient;
using Utils;

namespace Locadora.Controller
{
    public class ClienteController
    {
        public string ObterClientePorEmail(string email)
        {
            return  ""; 
        }



        public void AdicionarCliente(Cliente cliente)
        {
            var connection = new SqlConnection(ConnectionDB.GetConnectionString());

            connection.Open();

            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {



                    SqlCommand command = new SqlCommand(Cliente.INSERTCLIENTE, connection, transaction);

                    command.Parameters.AddWithValue("@Nome", cliente.Nome);
                    command.Parameters.AddWithValue("@Email", cliente.Email);
                    command.Parameters.AddWithValue("@Telefone", cliente.Telefone ?? (object)DBNull.Value);

                    //cliente.SetClienteId((int)command.ExecuteScalar());

                    cliente.SetClienteId(Convert.ToInt32(command.ExecuteScalar()));

                    connection.Close();

                    transaction.Commit();
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();
                    throw new Exception("Erro ao adicionar cliente: " + ex.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Erro inesperado ao adicionar cliente: " + ex.Message);
                }
                finally { connection.Close(); }



            }
        }

        public List<Cliente> ListarTodosClientes()
        {
            var connection = new SqlConnection(ConnectionDB.GetConnectionString());


            try
            {

                connection.Open();

                SqlCommand command = new SqlCommand(Cliente.SELECTALLCLIENTES, connection);

                SqlDataReader reader = command.ExecuteReader();

                List<Cliente> clientes = new List<Cliente>();

                while (reader.Read())
                {
                    //retorno do banco 
                    var cliente = new Cliente(reader["Nome"].ToString(),
                                               reader["Email"].ToString(),
                                               reader["Telefone"] != DBNull.Value ?
                                               reader["Telefone"].ToString() : null
                                               );

                    cliente.SetClienteId(Convert.ToInt32(reader["ClienteId"]));

                    clientes.Add(cliente);
                }

                connection.Close();

                return clientes;

            }
            catch (SqlException ex)
            {
                throw new Exception("Erro ao listar clientes: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro inesperado ao listar clientes: " + ex.Message);
            }
            finally
            {
                connection.Close();

            }
        }

        public Cliente BuscaClientePorEmail(string email)
        {
            SqlConnection connection = new SqlConnection(ConnectionDB.GetConnectionString());

            connection.Open();

            try
            {
                SqlCommand command = new SqlCommand(Cliente.SELECTCLIENTEPOREMAIL, connection);

                command.Parameters.AddWithValue("@Email", email);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var cliente = new Cliente(reader["Nome"].ToString(),
                                               reader["Email"].ToString(),
                                               reader["Telefone"] != DBNull.Value ?
                                               reader["Telefone"].ToString() : null
                                               );
                    cliente.SetClienteId(Convert.ToInt32(reader["ClienteId"]));
                    return cliente;
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Erro ao buscar cliente por email: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro inesperado ao buscar cliente por email: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }


        public void AtualizarTelefoneCliente(string telefone, string email)
        {
            // buscar o cliente
            // atualizar o telefone
            //salvar no banco

            var clienteEncontrado = this.BuscaClientePorEmail(email);

            if (clienteEncontrado == null)
            {
                throw new Exception("Cliente não encontrado para o email informado.");
            }
            clienteEncontrado.SetTelefone(telefone);

            SqlConnection connection = new SqlConnection(ConnectionDB.GetConnectionString());

            connection.Open();
            try
            {
                SqlCommand command = new SqlCommand(Cliente.UPDATEFONECLIENTE, connection);
                command.Parameters.AddWithValue("@Telefone", clienteEncontrado.Telefone);
                command.Parameters.AddWithValue("@IdCliente", clienteEncontrado.ClienteId);
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Erro ao atualizar telefone do cliente: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro inesperado ao atualizar telefone do cliente: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        public void DeletarClientePorEmail(string email)
        {
            var connection = new SqlConnection(ConnectionDB.GetConnectionString());

            connection.Open();

            try
            {
                SqlCommand command = new SqlCommand(Cliente.DELETPOREMAIL, connection);
                command.Parameters.AddWithValue("@Email", email);
                command.ExecuteNonQuery();
            
            }
            catch (SqlException ex)
            {
                throw new Exception("Erro ao atualizar telefone do cliente: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro inesperado ao atualizar telefone do cliente: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}