
using System;
using CadastroLegado.Dados;

namespace CadastroLegado.Negocio
{
    public class AutorizacaoService
    {
        private readonly UsuarioRepository _repositorio =
            new UsuarioRepository();

        public bool EhAdministrador(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return false;

            string perfil = _repositorio.ObterPerfil(login.Trim());

            return string.Equals(
                perfil,
                "Administrador",
                StringComparison.Ordinal);
        }
    }
}
