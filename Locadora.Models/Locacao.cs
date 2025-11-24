using Locadora.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.Models
{
    public class Locacao
    {
        public readonly static string INSERTLOCACAO = @"INSERT INTO tblLocacoes(ClienteID, VeiculoID, DataLocacao, DataDevolucaoPrevista, DataDevolucaoReal, 
                                                       ValorDiaria, ValorTotal, Multa, Status)
                                                       OUTPUT INSERTED.LocacaoID
                                                       VALUES
                                                       (@ClienteID, @VeiculoID, @DataLocacao, @DataDevolucaoPrevista, @DataDevolucaoReal, 
                                                       @ValorDiaria, @ValorTotal, @Multa, @Status);";

       

        public Guid LocacaoID { get; private set; }
        public int ClienteID { get; private set; }
        public int VeiculoID { get; private set; }
        public DateTime DataLocacao { get; private set; }
        public DateTime DataDevolucaoPrevista { get; private set; }
        public DateTime? DataDevolucaoReal { get; private set; }
        public decimal ValorDiaria { get; private set; }
        public decimal ValorTotal { get; private set; }
        public decimal Multa { get; private set; }
        public string Status { get; private set; }

        public Locacao(int clienteID, int veiculoID, decimal valorDiaria, int diasLocacao, string status)
        {
            ClienteID = clienteID;
            VeiculoID = veiculoID;
            DataLocacao = DateTime.Now;
            ValorDiaria = valorDiaria;
            ValorTotal = valorDiaria * diasLocacao;
            DataDevolucaoPrevista = DateTime.Now.AddDays(diasLocacao);
            Status = status;
        }

        //TODO: Definir os valores de cliente e veiculo como nome e modelo respectivamente
        public override string ToString()
        {
            return $"Cliente: {ClienteID}\nVeiculo: {VeiculoID}\n" +
                $"DataLocacao: {DataLocacao}\n" +
                $"DataDevolucaoPrevista: {DataDevolucaoPrevista}\n" +
                $"DataDevolucaoReal: {DataDevolucaoReal}\n" +
                $"ValorDiaria: {ValorDiaria}\nValorTotal: {ValorTotal}\n" +
                $"Multa: {Multa}\nStatus: {Status}";
        }
    }
}