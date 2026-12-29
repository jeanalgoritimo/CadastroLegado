using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace CadastroLegado.Web
{
    public class Global : HttpApplication
    {
        void Application_PreRequestHandlerExecute(object sender, EventArgs e)
        {
            var page = Context.CurrentHandler as System.Web.UI.Page;
            if (page == null) return;
            if (Context.User != null && Context.User.Identity.IsAuthenticated &&
                new CadastroLegado.Dados.UsuarioRepository().ObterPerfil(Context.User.Identity.Name) == null)
            {
                FormsAuthentication.SignOut();
                Response.Redirect("~/Login.aspx", true);
            }
            page.PreInit += (s, args) => {
                if (Context.Session != null)
                {
                    if (Context.Session["init"] == null) Context.Session["init"] = true;
                    page.ViewStateUserKey = Context.Session.SessionID;
                }
                Response.Cache.SetNoStore();
            };
        }
        void Application_Start(object sender, EventArgs e)
        {
            // Código que é executado na inicialização do aplicativo
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}