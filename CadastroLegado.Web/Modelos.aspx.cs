using System;

namespace CadastroLegado.Web
{
    public partial class Modelos : ComercialPage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Montar(Painel, "Modelos");
        }
    }
}
