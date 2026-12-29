
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace CadastroLegado.Dados
{
    public static class Conexao
    {
        public static SqlConnection Criar()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "CadastroLegadoDB"]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Connection string CadastroLegadoDB não encontrada.");

            return new SqlConnection(connectionString);
        }
    }
}
