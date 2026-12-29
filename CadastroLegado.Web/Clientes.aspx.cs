using System;

namespace CadastroLegado.Web
{
    public partial class Clientes : ComercialPage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Montar(Painel, "Clientes");
        }
    }
}
