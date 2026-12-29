
using System;
using CadastroLegado.Dados;

namespace CadastroLegado.Negocio
{
    public class AuditoriaService
    {
        private readonly AuditoriaRepository _repositorio =
            new AuditoriaRepository();

        public void Registrar(
            string login,
            string tipoEvento,
            string descricao,
            string enderecoIP = null)
        {
            if (string.IsNullOrWhiteSpace(tipoEvento))
                throw new ArgumentException(
                    "Tipo de evento obrigatório.");

            _repositorio.Registrar(
                login,
                tipoEvento,
                descricao,
                enderecoIP);
        }

        public AuditoriaConsultaResultado Consultar(
            string login,
            string tipoEvento,
            DateTime? dataInicioUtc,
            DateTime? dataFimExclusivoUtc,
            int pagina,
            int tamanhoPagina)
        {
            if (pagina < 1)
                throw new ArgumentOutOfRangeException(
                    nameof(pagina));

            if (tamanhoPagina < 1 || tamanhoPagina > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(tamanhoPagina));

            if (dataInicioUtc.HasValue &&
                dataFimExclusivoUtc.HasValue &&
                dataInicioUtc.Value >= dataFimExclusivoUtc.Value)
            {
                throw new ArgumentException(
                    "O período informado é inválido.");
            }

            return _repositorio.Consultar(
                login,
                tipoEvento,
                dataInicioUtc,
                dataFimExclusivoUtc,
                pagina,
                tamanhoPagina);
        }
    }
}
