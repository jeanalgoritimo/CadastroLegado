
using System;
using System.Web.Security;
using CadastroLegado.Negocio;
using CadastroLegado.Dados;

namespace CadastroLegado.Web
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack &&
                User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            lblMensagem.Text = string.Empty;
            mensagemContainer.Visible = false;

            string login = txtLogin.Text.Trim();
            string senha = txtSenha.Text;

            if (login.Length > 80 || senha.Length > 128 || string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(senha))
            {
                lblMensagem.Text = "Informe usuário e senha.";
                mensagemContainer.Visible = true;
                return;
            }

            var autenticacao = new AutenticacaoService();
            var auditoria = new AuditoriaService();

            string enderecoIP = Request.UserHostAddress;

            // Retorna o resultado detalhado da autenticação.
            ResultadoAutenticacao resultado =
                autenticacao.AutenticarDetalhado(login, senha);

            if (resultado != ResultadoAutenticacao.Sucesso)
            {
                string tipoEvento;
                string descricao;

                switch (resultado)
                {
                    case ResultadoAutenticacao.ContaBloqueada:
                        tipoEvento = "CONTA_BLOQUEADA";
                        descricao =
                            "Limite de tentativas de autenticação atingido.";
                        break;

                    case ResultadoAutenticacao.LoginBloqueado:
                        tipoEvento = "LOGIN_BLOQUEADO";
                        descricao =
                            "Tentativa durante bloqueio temporário.";
                        break;

                    default:
                        tipoEvento = "LOGIN_FALHA";
                        descricao =
                            "Tentativa de autenticação não autorizada.";
                        break;
                }

                auditoria.Registrar(
                    login,
                    tipoEvento,
                    descricao,
                    enderecoIP);

                // Mensagem genérica para não revelar
                // o estado da conta.
                lblMensagem.Text =
                    "Não foi possível entrar. Verifique suas credenciais. " +
                    "Se o problema persistir, aguarde alguns minutos " +
                    "e tente novamente.";

                mensagemContainer.Visible = true;
                return;
            }

            // Autenticação bem-sucedida.
            auditoria.Registrar(
                login,
                "LOGIN_SUCESSO",
                "Autenticação realizada com sucesso.",
                enderecoIP);

            FormsAuthentication.SetAuthCookie(login, false);

            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
