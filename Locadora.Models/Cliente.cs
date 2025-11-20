namespace Locadora.Models
{
    public class Cliente
    {
        public readonly static string INSERTCLIENTE = "INSERT INTO tblclientes VALUES(@Nome, @Email, @Telefone); " + "SELECT SCOPE_IDENTITY();";

        public readonly static string SELECTALLCLIENTES = "SELECT * FROM tblclientes;";

        public readonly static string UPDATEFONECLIENTE = "UPDATE tblClientes SET Telefone =@Telefone" + 
                                                   " WHERE ClienteId = @ClienteId;";
        public readonly static string SELECTCLIENTEPOREMAIL = "SELECT * FROM tblclientes WHERE Email = @Email;";

        public readonly static string DELETPOREMAIL = "DELETE FROM tblclientes WHERE Email = @Email;";

        public int ClienteId { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string? Telefone { get; private set; } = String.Empty;// Telefone pode ser nullo

        public Cliente(string nome, string email)
        {
            Nome = nome;
            Email = email;
        }

        public Cliente(string nome, string email, string? telefone) : this(nome, email)
        {
            Telefone = telefone;
        }
        //dois construtores para permitir a criação de um cliente com ou sem telefone

        public override string ToString()
        {
            return $"Nome: {Nome}\nEmail: {Email}\nTelefone: {Telefone}\n";
        }

        public void SetClienteId(int clienteId)
        {
            ClienteId = clienteId;
        }

        public void SetTelefone(string telefone)
        {
            Telefone = telefone;
        }
    }
}
