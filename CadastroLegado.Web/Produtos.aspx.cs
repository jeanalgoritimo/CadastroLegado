using System;

namespace CadastroLegado.Web
{
    public partial class Produtos : ComercialPage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Montar(Painel, "Produtos");
        }
    }
}
