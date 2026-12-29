using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using CadastroLegado.Negocio;

namespace CadastroLegado.Web
{
    public partial class Usuarios : Page
    {
        private readonly UsuarioService service = new UsuarioService();

        private string Autor
        {
            get { return User.Identity.Name; }
        }

        private int Id
        {
            get { return (int)(ViewState["UsuarioId"] ?? 0); }
            set { ViewState["UsuarioId"] = value; }
        }

        protected override void OnInit(EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || !new AutorizacaoService().EhAdministrador(Autor))
                throw new HttpException(403, "Acesso negado.");

            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Carregar();
        }

        private void Carregar()
        {
            gvUsuarios.DataSource = service.Listar(txtFiltro.Text, Autor);
            gvUsuarios.DataBind();
        }

        private void Limpar()
        {
            Id = 0;
            txtNome.Text = txtLogin.Text = txtSenha.Text = "";
            txtLogin.ReadOnly = false;
            ddlPerfil.SelectedValue = "Usuario";
            chkAtivo.Checked = true;
            gvUsuarios.SelectedIndex = -1;
        }

        protected void Novo(object sender, EventArgs e)
        {
            Limpar();
            lblMensagem.Text = "";
            lblMensagemModal.Text = "";
            AbrirModal();
        }

        protected void Buscar(object sender, EventArgs e)
        {
            Limpar();
            lblMensagem.Text = "";
            Carregar();
        }

        protected void Selecionar(object sender, EventArgs e)
        {
            lblMensagem.Text = "";
            lblMensagemModal.Text = "";
            int id = Convert.ToInt32(gvUsuarios.SelectedDataKey.Value);

            foreach (DataRow r in service.Listar(txtFiltro.Text, Autor).Rows)
            {
                if (Convert.ToInt32(r["Id"]) != id)
                    continue;

                Id = id;
                txtNome.Text = (string)r["Nome"];
                txtLogin.Text = (string)r["Login"];
                txtLogin.ReadOnly = true;
                ddlPerfil.SelectedValue = (string)r["Perfil"];
                chkAtivo.Checked = (bool)r["Ativo"];
                txtSenha.Text = "";
                AbrirModal();
                return;
            }

            // Usuário não está mais na listagem
            Limpar();
            Carregar();
            lblMensagem.Text = "Usuário não encontrado.";
        }

        protected void Salvar(object sender, EventArgs e)
        {
            lblMensagem.Text = "";

            try
            {
                service.Salvar(Id, txtNome.Text, txtLogin.Text, ddlPerfil.SelectedValue,
                    chkAtivo.Checked, txtSenha.Text, Autor, Request.UserHostAddress);

                Limpar();
                Carregar();
                lblMensagem.Text = "Usuário salvo com sucesso.";
            }
            catch (ArgumentException)
            {
                MostrarErroNoModal("Verifique os dados e o tamanho da senha.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MostrarErroNoModal("Login já cadastrado.");
                else if (ex.Number >= 50001 && ex.Number <= 50003)
                    MostrarErroNoModal("Operação não permitida.");
                else
                    throw;
            }
        }

        private void MostrarErroNoModal(string mensagem)
        {
            lblMensagemModal.Text = mensagem;
            AbrirModal();
        }

        private void AbrirModal()
        {
            ClientScript.RegisterStartupScript(GetType(), "abrirModal",
                "window.addEventListener('load', function () {" +
                " bootstrap.Modal.getOrCreateInstance(document.getElementById('modalUsuario')).show();" +
                " });", true);
        }
    }
}