
using System;
using System.Data;
using System.Data.SqlClient;

namespace CadastroLegado.Dados
{
    public class UsuarioRepository
    {
        public string ObterSenhaHash(string login)
        {
            const string sql = @"
                SELECT SenhaHash
                FROM Usuarios
                WHERE Login = @Login
                  AND Ativo = 1";

            using (var conexao = Conexao.Criar())
            using (var comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.Add("@Login", SqlDbType.NVarChar, 80)
                    .Value = login;

                conexao.Open();

                return comando.ExecuteScalar() as string;
            }
        }

        public void CriarUsuario(
            string nome, string login, string senhaHash, string perfil = "Usuario")
        {
            const string sql = @"
                INSERT INTO Usuarios
                    (Nome, Login, SenhaHash, Ativo, Perfil)
                VALUES
                    (@Nome, @Login, @SenhaHash, 1, @Perfil)";

            using (var conexao = Conexao.Criar())
            using (var comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.Add("@Nome", SqlDbType.NVarChar, 120)
                    .Value = nome;

                comando.Parameters.Add("@Login", SqlDbType.NVarChar, 80)
                    .Value = login;

                comando.Parameters.Add("@SenhaHash", SqlDbType.NVarChar, 500)
                    .Value = senhaHash;

                comando.Parameters.Add("@Perfil", SqlDbType.NVarChar, 30).Value = perfil;
                conexao.Open();
                comando.ExecuteNonQuery();
            }
        }


        public string ObterPerfil(string login)
        {
            const string sql = @"
                          SELECT Perfil
                            FROM dbo.Usuarios
                            WHERE Login = @Login
                            AND Ativo = 1";

            using (var conexao = Conexao.Criar())
            using (var comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.Add(
                    "@Login", SqlDbType.NVarChar, 80).Value = login;

                conexao.Open();

                return comando.ExecuteScalar() as string;
            }
        }

        public DataTable Listar(string filtro)
        {
            using (var c = Conexao.Criar())
            using (var cmd = new SqlCommand(@"SELECT TOP (500) Id, Nome, Login, Perfil, Ativo FROM dbo.Usuarios WHERE @Filtro = '' OR CHARINDEX(@Filtro, Nome) > 0 OR CHARINDEX(@Filtro, Login) > 0 ORDER BY Nome, Id", c))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@Filtro", SqlDbType.NVarChar, 120).Value = filtro;
                var tabela = new DataTable(); da.Fill(tabela); return tabela;
            }
        }

        public void SalvarAdministrativo(int id, string nome, string login, string perfil, bool ativo, string hash, string autor, string ip)
        {
            using (var c = Conexao.Criar())
            {
                c.Open();
                using (var tx = c.BeginTransaction(IsolationLevel.Serializable))
                using (var cmd = new SqlCommand(@"
                    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WITH (UPDLOCK,HOLDLOCK) WHERE Login=@Autor AND Ativo=1 AND Perfil='Administrador')
                        THROW 50001, 'Acesso negado.', 1;
                    IF @Id=0
                        INSERT dbo.Usuarios(Nome,Login,Perfil,Ativo,SenhaHash) VALUES(@Nome,@Login,@Perfil,@Ativo,@Hash);
                    ELSE BEGIN
                        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Id=@Id AND Login=@Login)
                            THROW 50002, 'Usuario inexistente ou login alterado.', 1;
                        IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Id=@Id AND Login=@Autor) AND (@Ativo=0 OR @Perfil<>'Administrador')
                            THROW 50003, 'Nao altere seu proprio acesso administrativo.', 1;
                        UPDATE dbo.Usuarios SET Nome=@Nome, Perfil=@Perfil, Ativo=@Ativo, SenhaHash=COALESCE(@Hash,SenhaHash) WHERE Id=@Id;
                    END;
                    INSERT dbo.AuditoriaAutenticacao(Login,TipoEvento,Descricao,EnderecoIP)
                    VALUES(@Autor,CASE WHEN @Id=0 THEN 'USUARIO_CRIADO' ELSE 'USUARIO_ALTERADO' END, LEFT(CONCAT('Usuario: ',@Login,'; Perfil: ',@Perfil,'; Ativo: ',@Ativo),300),@IP);", c, tx))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value=id;
                    cmd.Parameters.Add("@Nome", SqlDbType.NVarChar,120).Value=nome;
                    cmd.Parameters.Add("@Login", SqlDbType.NVarChar,80).Value=login;
                    cmd.Parameters.Add("@Perfil", SqlDbType.NVarChar,30).Value=perfil;
                    cmd.Parameters.Add("@Ativo", SqlDbType.Bit).Value=ativo;
                    cmd.Parameters.Add("@Hash", SqlDbType.NVarChar,500).Value=(object)hash ?? DBNull.Value;
                    cmd.Parameters.Add("@Autor", SqlDbType.NVarChar,80).Value=autor;
                    cmd.Parameters.Add("@IP", SqlDbType.NVarChar,45).Value=(object)ip ?? DBNull.Value;
                    cmd.ExecuteNonQuery(); tx.Commit();
                }
            }
        }

    }
}
