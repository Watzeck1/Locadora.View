using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.Models
{
    public class Funcionario
    {
        public readonly static string INSERTFUNCIONARIO = @"INSERT INTO tblFuncionarios(Nome, CPF, Email, Salario)
                                                           VALUES (@Nome,@CPF, @Email, @Salario);";

        public readonly static string SELECTALLFUNCIONARIO = @"SELECT FuncionarioID, Nome, CPF, Email, Salario FROM tblFuncionarios";

        public readonly static string SELECTFUNCIONARIOPOREMAIL = @"SELECT FuncionarioID, Nome, CPF, Email, Salario 
                                                                   FROM tblFuncionarios
                                                                    WHERE Email = @Email";
      

        public readonly static string UPDATESALARIOFUNCIONARIO = @"UPDATE tblFuncionarios
                                                                 SET Salario = @Salario
                                                                  WHERE FuncionarioID = @FuncionarioID";

       
        public readonly static string DELETEFUNCIONARIO = @"DELETE FROM tblFuncionarios
                                                           WHERE FuncionarioID = @FuncionarioID";


        public int FuncionarioID { get; private set; }
        public string Nome { get; private set; }
        public string CPF { get; private set; }
        public string Email { get; private set; }
        public decimal? Salario { get; private set; } = 0.0m;

        public Funcionario(string nome, string cPF, string email)
        {
            Nome = nome;
            CPF = cPF;
            Email = email;
        }

        public Funcionario(string nome, string cPF, string email, decimal salario)
            : this(nome, cPF, email)
        {
            Salario = salario;
        }
        public void setId(int id)
        {
            this.FuncionarioID = id;
        }

        public void setSalario(decimal salario)
        {
            this.Salario = salario;
        }

       
        public override string? ToString()
        {
            return $"Nome: {Nome}\nCPF: {CPF}\nEmail: {Email}\nSalário: {Salario}";
        }
    }
}