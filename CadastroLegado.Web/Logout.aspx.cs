using System;
using System.Web.UI;
namespace CadastroLegado.Web
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Logout somente pelo botão POST da master.
            Response.Redirect("~/Default.aspx", true);
        }
    }
}
