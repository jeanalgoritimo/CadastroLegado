
using System;
using System.Data;
using System.Data.SqlClient;

namespace CadastroLegado.Dados
{
    public class AuditoriaRepository
    {
        public void Registrar(
            string login,
            string tipoEvento,
            string descricao,
            string enderecoIP)
        {
            const string sql = @"
                INSERT INTO dbo.AuditoriaAutenticacao
                    (Login, TipoEvento, Descricao, EnderecoIP)
                VALUES
                    (@Login, @TipoEvento, @Descricao, @EnderecoIP)";

            using (var conexao = Conexao.Criar())
            using (var comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.Add(
                    "@Login", SqlDbType.NVarChar, 80).Value =
                    (object)login ?? DBNull.Value;

                comando.Parameters.Add(
                    "@TipoEvento", SqlDbType.NVarChar, 40).Value =
                    tipoEvento;

                comando.Parameters.Add(
                    "@Descricao", SqlDbType.NVarChar, 300).Value =
                    (object)descricao ?? DBNull.Value;

                comando.Parameters.Add(
                    "@EnderecoIP", SqlDbType.NVarChar, 45).Value =
                    (object)enderecoIP ?? DBNull.Value;

                conexao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public AuditoriaConsultaResultado Consultar(
            string login,
            string tipoEvento,
            DateTime? dataInicioUtc,
            DateTime? dataFimExclusivoUtc,
            int pagina,
            int tamanhoPagina)
        {
            const string filtros = @"
                FROM dbo.AuditoriaAutenticacao
                WHERE (@Login IS NULL OR Login = @Login)
                  AND (@TipoEvento IS NULL
                       OR TipoEvento = @TipoEvento)
                  AND (@DataInicio IS NULL
                       OR DataEventoUtc >= @DataInicio)
                  AND (@DataFim IS NULL
                       OR DataEventoUtc < @DataFim)";

            string sqlResumo = @"
                SELECT
                    COUNT(*) AS TotalRegistros,
                    COALESCE(SUM(CASE
                        WHEN TipoEvento = 'LOGIN_SUCESSO'
                        THEN 1 ELSE 0 END), 0) AS TotalSucessos,
                    COALESCE(SUM(CASE
                        WHEN TipoEvento = 'LOGIN_FALHA'
                        THEN 1 ELSE 0 END), 0) AS TotalFalhas,
                    COALESCE(SUM(CASE
                        WHEN TipoEvento IN
                            ('CONTA_BLOQUEADA', 'LOGIN_BLOQUEADO')
                        THEN 1 ELSE 0 END), 0) AS TotalBloqueios
                " + filtros;

            string sqlPagina = @"
                SELECT
                    Id,
                    Login,
                    TipoEvento,
                    Descricao,
                    EnderecoIP,
                    DataEventoUtc
                " + filtros + @"
                ORDER BY DataEventoUtc DESC, Id DESC
                OFFSET @Offset ROWS
                FETCH NEXT @TamanhoPagina ROWS ONLY";

            var resultado = new AuditoriaConsultaResultado
            {
                Registros = new DataTable()
            };

            using (var conexao = Conexao.Criar())
            {
                conexao.Open();

                using (var comando = new SqlCommand(
                    sqlResumo, conexao))
                {
                    AdicionarFiltros(
                        comando, login, tipoEvento,
                        dataInicioUtc, dataFimExclusivoUtc);

                    using (var leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            resultado.TotalRegistros =
                                Convert.ToInt32(leitor[0]);

                            resultado.TotalSucessos =
                                Convert.ToInt32(leitor[1]);

                            resultado.TotalFalhas =
                                Convert.ToInt32(leitor[2]);

                            resultado.TotalBloqueios =
                                Convert.ToInt32(leitor[3]);
                        }
                    }
                }

                using (var comando = new SqlCommand(
                    sqlPagina, conexao))
                {
                    AdicionarFiltros(
                        comando, login, tipoEvento,
                        dataInicioUtc, dataFimExclusivoUtc);

                    comando.Parameters.Add(
                        "@Offset", SqlDbType.Int).Value =
                        (pagina - 1) * tamanhoPagina;

                    comando.Parameters.Add(
                        "@TamanhoPagina", SqlDbType.Int).Value =
                        tamanhoPagina;

                    using (var adaptador =
                        new SqlDataAdapter(comando))
                    {
                        adaptador.Fill(resultado.Registros);
                    }
                }
            }

            return resultado;
        }

        private static void AdicionarFiltros(
            SqlCommand comando,
            string login,
            string tipoEvento,
            DateTime? dataInicio,
            DateTime? dataFim)
        {
            comando.Parameters.Add(
                "@Login", SqlDbType.NVarChar, 80).Value =
                string.IsNullOrWhiteSpace(login)
                    ? (object)DBNull.Value
                    : login;

            comando.Parameters.Add(
                "@TipoEvento", SqlDbType.NVarChar, 40).Value =
                string.IsNullOrWhiteSpace(tipoEvento)
                    ? (object)DBNull.Value
                    : tipoEvento;

            comando.Parameters.Add(
                "@DataInicio", SqlDbType.DateTime2).Value =
                dataInicio.HasValue
                    ? (object)dataInicio.Value
                    : DBNull.Value;

            comando.Parameters.Add(
                "@DataFim", SqlDbType.DateTime2).Value =
                dataFim.HasValue
                    ? (object)dataFim.Value
                    : DBNull.Value;
        }
    }
}
