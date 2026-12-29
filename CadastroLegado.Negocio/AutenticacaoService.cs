
using System;
using System.Security.Cryptography;
using CadastroLegado.Dados;

namespace CadastroLegado.Negocio
{
    public class AutenticacaoService
    {
        private readonly UsuarioRepository _usuarios =
            new UsuarioRepository();

        private readonly ControleTentativasRepository _tentativas =
            new ControleTentativasRepository();


        public bool Autenticar(string login, string senha)
        {
            return AutenticarDetalhado(login, senha)
                == ResultadoAutenticacao.Sucesso;
        }

        public ResultadoAutenticacao AutenticarDetalhado(
            string login,
            string senha)
        {
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrEmpty(senha) || senha.Length > 128)
            {
                return ResultadoAutenticacao.CredenciaisInvalidas;
            }

            login = login.Trim();

            if (login.Length > 80)
            {
                return ResultadoAutenticacao.CredenciaisInvalidas;
            }

            return _tentativas.Autenticar(
                login,
                hashArmazenado =>
                    VerificarSenha(senha, hashArmazenado));
        }


        public void CadastrarUsuario(
            string nome,
            string login,
            string senha, string perfil = "Usuario")
        {
            if (string.IsNullOrWhiteSpace(nome) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(senha))
            {
                throw new ArgumentException(
                    "Preencha todos os campos.");
            }

            nome = nome.Trim();
            login = login.Trim();

            if (nome.Length > 120 || login.Length > 80)
            {
                throw new ArgumentException(
                    "Nome ou login excede o tamanho permitido.");
            }

            _usuarios.CriarUsuario(nome, login, GerarHash(senha), perfil);
        }

        public static string GerarHash(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha) || senha.Length < 12 || senha.Length > 128)
                throw new ArgumentException("A senha deve ter entre 12 e 128 caracteres.");
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            const int iteracoes = 210000;

            byte[] hash;

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                senha,
                salt,
                iteracoes,
                HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(32);
            }

            string senhaHash =
                "PBKDF2-SHA256:" +
                iteracoes + ":" +
                Convert.ToBase64String(salt) + ":" +
                Convert.ToBase64String(hash);

            return senhaHash;
        }

        private static bool VerificarSenha(
            string senha,
            string senhaArmazenada)
        {
            try
            {
                string[] partes = senhaArmazenada.Split(':');

                if (partes.Length != 4 ||
                    partes[0] != "PBKDF2-SHA256")
                {
                    return false;
                }

                int iteracoes = int.Parse(partes[1]);

                if (iteracoes < 100000 ||
                    iteracoes > 1000000)
                {
                    return false;
                }

                byte[] salt =
                    Convert.FromBase64String(partes[2]);

                byte[] esperado =
                    Convert.FromBase64String(partes[3]);

                if (salt.Length != 16 ||
                    esperado.Length != 32)
                {
                    return false;
                }

                byte[] calculado;

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    senha,
                    salt,
                    iteracoes,
                    HashAlgorithmName.SHA256))
                {
                    calculado =
                        pbkdf2.GetBytes(esperado.Length);
                }

                return FixedTimeEquals(
                    calculado,
                    esperado);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(
            byte[] esquerda,
            byte[] direita)
        {
            if (esquerda == null ||
                direita == null ||
                esquerda.Length != direita.Length)
            {
                return false;
            }

            int diferenca = 0;

            for (int i = 0; i < esquerda.Length; i++)
            {
                diferenca |=
                    esquerda[i] ^ direita[i];
            }

            return diferenca == 0;
        }
    }
}
