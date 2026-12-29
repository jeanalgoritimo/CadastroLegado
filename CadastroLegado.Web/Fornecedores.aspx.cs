using System;

namespace CadastroLegado.Web
{
    public partial class Fornecedores : ComercialPage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Montar(Painel, "Fornecedores");
        }
    }
}
