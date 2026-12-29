using System;

namespace CadastroLegado.Web
{
    public partial class Categorias : ComercialPage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Montar(Painel, "Categorias");
        }
    }
}
