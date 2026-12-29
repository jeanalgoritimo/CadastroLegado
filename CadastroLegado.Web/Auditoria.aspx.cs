
using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using CadastroLegado.Negocio;

namespace CadastroLegado.Web
{
    public partial class Auditoria : Page
    {
        private const int TamanhoPagina = 10;

        private int PaginaAtual
        {
            get
            {
                return ViewState["PaginaAtual"] == null
                    ? 1
                    : (int)ViewState["PaginaAtual"];
            }
            set
            {
                ViewState["PaginaAtual"] = value;
            }
        }

        protected override void OnInit(EventArgs e)
        {
            if (Context.User == null ||
                Context.User.Identity == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                throw new HttpException(401, "Autenticação necessária.");
            }

            var autorizacao = new AutorizacaoService();

            if (!autorizacao.EhAdministrador(
                Context.User.Identity.Name))
            {
                throw new HttpException(
                    403,
                    "Acesso negado.");
            }

            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                PaginaAtual = 1;
                CarregarAuditoria();
            }
        }

        protected void btnPesquisar_Click(
            object sender, EventArgs e)
        {
            PaginaAtual = 1;
            CarregarAuditoria();
        }

        protected void btnLimpar_Click(
            object sender, EventArgs e)
        {
            txtFiltroLogin.Text = string.Empty;
            ddlTipoEvento.SelectedIndex = 0;
            txtDataInicio.Text = string.Empty;
            txtDataFim.Text = string.Empty;

            PaginaAtual = 1;
            CarregarAuditoria();
        }

        protected void btnAnterior_Click(
            object sender, EventArgs e)
        {
            if (PaginaAtual > 1)
                PaginaAtual--;

            CarregarAuditoria();
        }

        protected void btnProximo_Click(
            object sender, EventArgs e)
        {
            PaginaAtual++;
            CarregarAuditoria();
        }

        private void CarregarAuditoria()
        {
            lblErro.Text = string.Empty;

            DateTime? inicio;
            DateTime? fim;

            if (!TentarLerData(txtDataInicio.Text, out inicio) ||
                !TentarLerData(txtDataFim.Text, out fim))
            {
                lblErro.Text = "Informe datas válidas.";
                return;
            }

            DateTime? fimExclusivo = fim.HasValue
                ? fim.Value.AddDays(1)
                : (DateTime?)null;

            try
            {
                var service = new AuditoriaService();

                var resultado = service.Consultar(
                    txtFiltroLogin.Text.Trim(),
                    ddlTipoEvento.SelectedValue,
                    inicio,
                    fimExclusivo,
                    PaginaAtual,
                    TamanhoPagina);

                int totalPaginas = Math.Max(
                    1,
                    (int)Math.Ceiling(
                        resultado.TotalRegistros /
                        (double)TamanhoPagina));

                if (PaginaAtual > totalPaginas)
                {
                    PaginaAtual = totalPaginas;
                    CarregarAuditoria();
                    return;
                }

                gvAuditoria.DataSource = resultado.Registros;
                gvAuditoria.DataBind();

                lblSucessos.Text =
                    resultado.TotalSucessos.ToString();

                lblFalhas.Text =
                    resultado.TotalFalhas.ToString();

                lblBloqueios.Text =
                    resultado.TotalBloqueios.ToString();

                lblPaginacao.Text = string.Format(
                    "Página {0} de {1} | {2} registros",
                    PaginaAtual,
                    totalPaginas,
                    resultado.TotalRegistros);

                btnAnterior.Enabled = PaginaAtual > 1;
                btnProximo.Enabled = PaginaAtual < totalPaginas;
            }
            catch (ArgumentException)
            {
                lblErro.Text =
                    "Verifique o período informado.";
            }
        }

        protected void Exportar(object sender, EventArgs e)
        {
            DateTime? inicio, fim;
            if (!TentarLerData(txtDataInicio.Text, out inicio) || !TentarLerData(txtDataFim.Text, out fim) || (inicio.HasValue && fim.HasValue && inicio.Value > fim.Value))
            { lblErro.Text = "Período inválido."; return; }
            var service = new AuditoriaService();
            var resultado = service.Consultar(txtFiltroLogin.Text.Trim(), ddlTipoEvento.SelectedValue, inicio, fim.HasValue ? fim.Value.AddDays(1) : (DateTime?)null, PaginaAtual, TamanhoPagina);
            var csv = new System.Text.StringBuilder("Id;Login;TipoEvento;Descricao;EnderecoIP;DataEventoUtc\r\n");
            foreach (System.Data.DataRow linha in resultado.Registros.Rows)
            {
                var campos = new string[linha.ItemArray.Length];
                for (int i=0; i<campos.Length; i++) campos[i] = CampoCsv(Convert.ToString(linha[i], CultureInfo.InvariantCulture));
                csv.AppendLine(string.Join(";", campos));
            }
            service.Registrar(User.Identity.Name, "AUDITORIA_EXPORTADA", "Exportação da página de auditoria.", Request.UserHostAddress);
            Response.Clear(); Response.ContentType = "text/csv"; Response.ContentEncoding = System.Text.Encoding.UTF8;
            Response.AddHeader("Content-Disposition", "attachment; filename=auditoria.csv");
            Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble()); Response.Write(csv.ToString()); Response.End();
        }
        private static string CampoCsv(string valor)
        {
            string limpo = valor.TrimStart();
            if (limpo.Length > 0 && "=+-@".IndexOf(limpo[0]) >= 0) valor = "'" + valor;
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }

        private static bool TentarLerData(
            string texto,
            out DateTime? data)
        {
            data = null;

            if (string.IsNullOrWhiteSpace(texto))
                return true;

            DateTime valor;

            if (!DateTime.TryParseExact(
                texto,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out valor))
            {
                return false;
            }

            if (valor.Date == DateTime.MaxValue.Date) return false;
            data = valor;
            return true;
        }
    }
}
