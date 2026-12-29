
using System;
using System.Data;
using System.Data.SqlClient;

namespace CadastroLegado.Dados
{
    public class ControleTentativasRepository
    {
        private const int LimiteTentativas = 5;
        private const int JanelaMinutos = 15;
        private const int BloqueioMinutos = 15;

        public ResultadoAutenticacao Autenticar(
            string login,
            Func<string, bool> verificarSenha)
        {
            using (var conexao = Conexao.Criar())
            {
                conexao.Open();

                using (var transacao = conexao.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    try
                    {
                        int tentativas = 0;
                        DateTime? primeiraTentativa = null;
                        DateTime? bloqueadoAte = null;
                        bool registroExiste = false;

                        const string consultarControle = @"
                            SELECT
                                Tentativas,
                                PrimeiraTentativaUtc,
                                BloqueadoAteUtc
                            FROM dbo.ControleTentativasLogin
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE Login = @Login";

                        using (var comando = new SqlCommand(
                            consultarControle, conexao, transacao))
                        {
                            AdicionarLogin(comando, login);

                            using (var leitor = comando.ExecuteReader())
                            {
                                if (leitor.Read())
                                {
                                    registroExiste = true;
                                    tentativas = leitor.GetInt32(0);

                                    if (!leitor.IsDBNull(1))
                                    {
                                        primeiraTentativa =
                                            leitor.GetDateTime(1);
                                    }

                                    if (!leitor.IsDBNull(2))
                                    {
                                        bloqueadoAte =
                                            leitor.GetDateTime(2);
                                    }
                                }
                            }
                        }

                        DateTime agora = DateTime.UtcNow;

                        // 1. Verifica se a conta está bloqueada
                        if (bloqueadoAte.HasValue &&
                            bloqueadoAte.Value > agora)
                        {
                            transacao.Commit();

                            return ResultadoAutenticacao.LoginBloqueado;
                        }

                        // 2. Consulta o hash do usuário ativo
                        const string consultarUsuario = @"
                            SELECT SenhaHash
                            FROM dbo.Usuarios
                            WHERE Login = @Login
                              AND Ativo = 1";

                        string senhaHash;

                        using (var comando = new SqlCommand(
                            consultarUsuario, conexao, transacao))
                        {
                            AdicionarLogin(comando, login);

                            senhaHash =
                                comando.ExecuteScalar() as string;
                        }

                        bool senhaValida =
                            !string.IsNullOrEmpty(senhaHash) &&
                            verificarSenha(senhaHash);

                        // 3. Autenticação bem-sucedida
                        if (senhaValida)
                        {
                            if (registroExiste)
                            {
                                const string limpar = @"
                                    UPDATE dbo.ControleTentativasLogin
                                    SET Tentativas = 0,
                                        PrimeiraTentativaUtc = NULL,
                                        BloqueadoAteUtc = NULL
                                    WHERE Login = @Login";

                                using (var comando = new SqlCommand(
                                    limpar, conexao, transacao))
                                {
                                    AdicionarLogin(comando, login);
                                    comando.ExecuteNonQuery();
                                }
                            }

                            transacao.Commit();

                            return ResultadoAutenticacao.Sucesso;
                        }

                        // 4. Reinicia a janela de tentativas
                        bool reiniciar =
                            !primeiraTentativa.HasValue ||
                            primeiraTentativa.Value.AddMinutes(
                                JanelaMinutos) <= agora ||
                            (bloqueadoAte.HasValue &&
                             bloqueadoAte.Value <= agora);

                        if (reiniciar)
                        {
                            tentativas = 0;
                            primeiraTentativa = agora;
                        }

                        // 5. Incrementa o contador
                        tentativas++;

                        DateTime? novoBloqueio =
                            tentativas >= LimiteTentativas
                                ? agora.AddMinutes(BloqueioMinutos)
                                : (DateTime?)null;

                        // 6. Atualiza o registro existente
                        if (registroExiste)
                        {
                            const string atualizar = @"
                                UPDATE dbo.ControleTentativasLogin
                                SET Tentativas = @Tentativas,
                                    PrimeiraTentativaUtc = @Primeira,
                                    BloqueadoAteUtc = @Bloqueado
                                WHERE Login = @Login";

                            using (var comando = new SqlCommand(
                                atualizar, conexao, transacao))
                            {
                                AdicionarLogin(comando, login);

                                AdicionarEstado(
                                    comando,
                                    tentativas,
                                    primeiraTentativa.Value,
                                    novoBloqueio);

                                comando.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // 7. Insere o primeiro registro
                            const string inserir = @"
                                INSERT INTO dbo.ControleTentativasLogin
                                (
                                    Login,
                                    Tentativas,
                                    PrimeiraTentativaUtc,
                                    BloqueadoAteUtc
                                )
                                VALUES
                                (
                                    @Login,
                                    @Tentativas,
                                    @Primeira,
                                    @Bloqueado
                                )";

                            using (var comando = new SqlCommand(
                                inserir, conexao, transacao))
                            {
                                AdicionarLogin(comando, login);

                                AdicionarEstado(
                                    comando,
                                    tentativas,
                                    primeiraTentativa.Value,
                                    novoBloqueio);

                                comando.ExecuteNonQuery();
                            }
                        }

                        transacao.Commit();

                        // 8. Retorna o resultado da tentativa
                        return novoBloqueio.HasValue
                            ? ResultadoAutenticacao.ContaBloqueada
                            : ResultadoAutenticacao.CredenciaisInvalidas;
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void AdicionarLogin(
            SqlCommand comando,
            string login)
        {
            comando.Parameters.Add(
                "@Login", SqlDbType.NVarChar, 80).Value = login;
        }

        private static void AdicionarEstado(
            SqlCommand comando,
            int tentativas,
            DateTime primeira,
            DateTime? bloqueado)
        {
            comando.Parameters.Add(
                "@Tentativas", SqlDbType.Int).Value = tentativas;

            comando.Parameters.Add(
                "@Primeira", SqlDbType.DateTime2).Value = primeira;

            comando.Parameters.Add(
                "@Bloqueado", SqlDbType.DateTime2).Value =
                bloqueado.HasValue
                    ? (object)bloqueado.Value
                    : DBNull.Value;
        }
    }
}
