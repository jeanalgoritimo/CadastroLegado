
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using CadastroLegado.Negocio;

namespace CadastroLegado.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            menuAuditoria.Visible = false;

            if (Context.User != null &&
                Context.User.Identity != null &&
                Context.User.Identity.IsAuthenticated)
            {
                var autorizacao = new AutorizacaoService();

                menuAuditoria.Visible =
                    autorizacao.EhAdministrador(
                        Context.User.Identity.Name);
            }

            if (Context.User == null ||
                Context.User.Identity == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            menuUsuarios.Visible = menuAuditoria.Visible;
            lblUsuarioLogado.Text = HttpUtility.HtmlEncode(Context.User.Identity.Name);

            ConfigurarCache();
        }


        protected void btnSair_Click(object sender, EventArgs e)
        {
            string login = Context.User.Identity.Name;

            var auditoria = new AuditoriaService();

            try { auditoria.Registrar(login, "LOGOUT", "Usuário encerrou a sessão.", Request.UserHostAddress); }
            finally { FormsAuthentication.SignOut(); Session.Clear(); Session.Abandon(); }


            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }


        private void ConfigurarCache()
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddMinutes(-1));
        }
    }
}
