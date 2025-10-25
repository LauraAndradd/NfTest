using Dapper;
using Microsoft.Data.SqlClient;
using NfTest.Models;
using System.Linq.Expressions;
using System.Transactions;

namespace NfTest.Repositories
{
    public class NotaFiscalRepository
    {

        //propriedade privada - conection string
        private readonly string _connectionString;


        //construtor publico
        public NotaFiscalRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task SaveNotesAsync(IEnumerable<NotaFiscal> notas)
        {

            //cria a string de insercao
            const string sql = @"INSERT INTO NotaFiscalServico (Numero, Prestador, Tomador, DataEmissao, Descricao, Valor) 
                                    Values (@Numero, @Prestador, @Tomador, @DataEmissao, @Descricao, @Valor)";

            //abre a conexao 
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            //pra cada nota 
            try
            {
                foreach (var nota in notas)
                {
                    await connection.ExecuteAsync(sql, nota, transaction);
                }

                transaction.Commit();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
