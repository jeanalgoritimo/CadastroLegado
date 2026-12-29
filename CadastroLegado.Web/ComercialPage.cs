using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CadastroLegado.Negocio;

namespace CadastroLegado.Web
{
    public class ComercialPage : Page
    {
        private readonly ComercialService svc = new ComercialService();
        private readonly Dictionary<string, Control> campos = new Dictionary<string, Control>();

        protected string Modulo;
        protected Panel Area;

        private Panel linha;
        private GridView grid;
        private TextBox filtro;
        private Label msg, msgModal, pag;
        private Button anterior, proximo;
        private DropDownList categoria;

        private string Autor
        {
            get { return User.Identity.Name; }
        }

        private int Id
        {
            get { return (int)(ViewState["id"] ?? 0); }
            set { ViewState["id"] = value; }
        }

        private int Pagina
        {
            get { return (int)(ViewState["pg"] ?? 0); }
            set { ViewState["pg"] = value; }
        }

        protected override void OnInit(EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || !new AutorizacaoService().EhAdministrador(Autor))
                throw new HttpException(403, "Acesso negado.");

            base.OnInit(e);
        }

        protected void Montar(Panel area, string modulo)
        {
            Area = area;
            Modulo = modulo;

            msg = new Label { ID = "msg", CssClass = "d-block mb-3" };
            area.Controls.Add(msg);

            var novo = new Panel { CssClass = "mb-3" };
            Botao(novo, "novo", "Novo", Novo, "btn btn-primary");
            area.Controls.Add(novo);

            var busca = new Panel { CssClass = "d-flex gap-2 mb-3", DefaultButton = "buscar" };
            filtro = new TextBox { ID = "filtro", MaxLength = 150, CssClass = "form-control" };
            filtro.Attributes["placeholder"] = "Pesquisar por nome";
            busca.Controls.Add(filtro);
            Botao(busca, "buscar", "Buscar", Buscar, "btn btn-outline-primary");
            area.Controls.Add(busca);

            area.Controls.Add(new LiteralControl("<p class=\"text-muted\">Até 20 registros por página.</p>"));

            MontarGrade(area);
            MontarModal(area);

            if (!IsPostBack)
            {
                CarregarOpcoes();
                Carregar();
            }
        }

        private void MontarGrade(Panel area)
        {
            grid = new GridView
            {
                ID = "grid",
                AutoGenerateColumns = true,
                DataKeyNames = new[] { "Id" },
                CssClass = "table table-striped",
                EmptyDataText = "Nenhum registro."
            };

            grid.Columns.Add(new CommandField { ShowSelectButton = true, SelectText = "Editar" });
            grid.Columns.Add(new ButtonField
            {
                Text = Modulo == "Produtos" ? "Inativar" : "Excluir",
                CommandName = "Remover",
                ButtonType = ButtonType.Button
            });

            grid.RowCommand += Comando;
            grid.RowDataBound += (s, e) =>
            {
                if (e.Row.RowType != DataControlRowType.DataRow)
                    return;

                var b = e.Row.Cells[1].Controls[0] as Button;
                if (b != null)
                    b.OnClientClick = "return confirm('Confirma esta operação?');";
            };
            grid.SelectedIndexChanged += (s, e) => Editar(Convert.ToInt32(grid.SelectedDataKey.Value));

            var tabela = new Panel { CssClass = "table-responsive" };
            tabela.Controls.Add(grid);
            area.Controls.Add(tabela);

            anterior = Botao(area, "ant", "Anterior", (s, e) => { if (Pagina > 0) Pagina--; Carregar(); });
            pag = new Label { ID = "pag" };
            area.Controls.Add(pag);
            proximo = Botao(area, "prox", "Próximo", (s, e) => { Pagina++; Carregar(); });
        }

        private void MontarModal(Panel area)
        {
            var modal = new Panel { ID = "modal", ClientIDMode = ClientIDMode.Static, CssClass = "modal fade" };
            modal.Attributes["tabindex"] = "-1";
            modal.Attributes["aria-hidden"] = "true";

            var dialog = new Panel { CssClass = "modal-dialog modal-lg modal-dialog-centered" };
            var content = new Panel { CssClass = "modal-content", DefaultButton = "salvar" };

            content.Controls.Add(new LiteralControl(
                "<div class=\"modal-header\">" +
                "<h5 class=\"modal-title\">Cadastro de " + Modulo + "</h5>" +
                "<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"modal\" aria-label=\"Fechar\"></button>" +
                "</div>"));

            var corpo = new Panel { CssClass = "modal-body" };
            msgModal = new Label { ID = "msgModal", CssClass = "d-block text-danger mb-3", EnableViewState = false };
            corpo.Controls.Add(msgModal);

            linha = new Panel { CssClass = "row g-3" };
            corpo.Controls.Add(linha);
            MontarCampos();
            content.Controls.Add(corpo);

            var rodape = new Panel { CssClass = "modal-footer" };
            rodape.Controls.Add(new LiteralControl(
                "<button type=\"button\" class=\"btn btn-secondary\" data-bs-dismiss=\"modal\">Cancelar</button>"));
            Botao(rodape, "salvar", "Salvar", Salvar, "btn btn-primary");
            content.Controls.Add(rodape);

            dialog.Controls.Add(content);
            modal.Controls.Add(dialog);
            area.Controls.Add(modal);
        }

        private void MontarCampos()
        {
            if (Modulo == "Produtos")
            {
                categoria = new DropDownList { ID = "categoria", CssClass = "form-select", AutoPostBack = true };
                categoria.SelectedIndexChanged += (s, e) =>
                {
                    CarregarModelos();
                    AbrirModal();
                };
                Campo("Categoria", categoria);
            }

            switch (Modulo)
            {
                case "Categorias":
                    Adicionar("Nome", "Nome", new TextBox { ID = "Nome", MaxLength = 100, CssClass = "form-control" });
                    Adicionar("Descricao", "Descrição", new TextBox { ID = "Descricao", MaxLength = 300, CssClass = "form-control" });
                    break;

                case "Clientes":
                    Adicionar("Nome", "Nome", new TextBox { ID = "Nome", MaxLength = 150, CssClass = "form-control" });
                    Adicionar("Email", "E-mail", new TextBox { ID = "Email", MaxLength = 150, CssClass = "form-control" });
                    Adicionar("Telefone", "Telefone", new TextBox { ID = "Telefone", MaxLength = 20, CssClass = "form-control" });
                    Adicionar("Documento", "Documento", new TextBox { ID = "Documento", MaxLength = 20, CssClass = "form-control" });
                    break;

                case "Fornecedores":
                    Adicionar("RazaoSocial", "Razão social", new TextBox { ID = "RazaoSocial", MaxLength = 150, CssClass = "form-control" });
                    Adicionar("Cnpj", "CNPJ", new TextBox { ID = "Cnpj", MaxLength = 18, CssClass = "form-control" });
                    Adicionar("Email", "E-mail", new TextBox { ID = "Email", MaxLength = 150, CssClass = "form-control" });
                    Adicionar("Telefone", "Telefone", new TextBox { ID = "Telefone", MaxLength = 20, CssClass = "form-control" });
                    break;

                case "Modelos":
                    Adicionar("CategoriaId", "Categoria", new DropDownList { ID = "CategoriaId", CssClass = "form-select" });
                    Adicionar("Nome", "Nome", new TextBox { ID = "Nome", MaxLength = 100, CssClass = "form-control" });
                    break;

                case "Produtos":
                    Adicionar("Nome", "Nome", new TextBox { ID = "Nome", MaxLength = 150, CssClass = "form-control" });
                    Adicionar("ModeloId", "Modelo", new DropDownList { ID = "ModeloId", CssClass = "form-select" });
                    Adicionar("FornecedorId", "Fornecedor", new DropDownList { ID = "FornecedorId", CssClass = "form-select" });
                    Adicionar("Preco", "Preço", new TextBox { ID = "Preco", MaxLength = 30, CssClass = "form-control" });
                    Adicionar("Estoque", "Estoque", new TextBox { ID = "Estoque", MaxLength = 30, CssClass = "form-control" });
                    Adicionar("Ativo", "Ativo", new CheckBox { ID = "Ativo", Text = "Ativo", Checked = true });
                    break;
            }
        }

        private void Campo(string titulo, Control c)
        {
            var coluna = new Panel { CssClass = c is CheckBox ? "col-md-6 d-flex align-items-end" : "col-md-6" };

            if (!(c is CheckBox))
                coluna.Controls.Add(new Label { Text = titulo, AssociatedControlID = c.ID, CssClass = "form-label" });

            coluna.Controls.Add(c);
            linha.Controls.Add(coluna);
        }

        private void Adicionar(string id, string titulo, Control c)
        {
            campos.Add(id, c);
            Campo(titulo, c);
        }

        private Button Botao(Control p, string id, string texto, EventHandler h, string css = "btn btn-outline-primary my-2 me-2")
        {
            var b = new Button { ID = id, Text = texto, CssClass = css, CausesValidation = false };
            b.Click += h;
            p.Controls.Add(b);
            return b;
        }

        private void Opcoes(DropDownList ddl, string tipo, int cat)
        {
            ddl.DataSource = svc.Opcoes(tipo, cat, Autor);
            ddl.DataTextField = "Nome";
            ddl.DataValueField = "Id";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("Selecione", "0"));
        }

        private void CarregarOpcoes()
        {
            if (categoria != null)
                Opcoes(categoria, "CategoriaId", 0);

            foreach (var c in campos)
            {
                if (c.Value is DropDownList)
                    Opcoes((DropDownList)c.Value, c.Key, 0);
            }
        }

        private void CarregarModelos()
        {
            Opcoes((DropDownList)campos["ModeloId"], "ModeloId", int.Parse(categoria.SelectedValue));
        }

        private void Carregar()
        {
            var t = svc.Listar(Modulo, filtro.Text, Pagina, Autor);
            bool mais = t.Rows.Count > 20;

            if (mais)
                t.Rows.RemoveAt(20);

            grid.DataSource = t;
            grid.DataBind();
            anterior.Enabled = Pagina > 0;
            proximo.Enabled = mais;
            pag.Text = " Página " + (Pagina + 1) + " ";
        }

        private void Limpar()
        {
            Id = 0;

            foreach (var c in campos.Values)
            {
                if (c is TextBox)
                    ((TextBox)c).Text = "";
                else if (c is CheckBox)
                    ((CheckBox)c).Checked = true;
            }

            CarregarOpcoes();
            grid.SelectedIndex = -1;
        }

        private void Novo(object s, EventArgs e)
        {
            Limpar();
            msg.Text = "";
            msgModal.Text = "";
            AbrirModal();
        }

        private void Buscar(object s, EventArgs e)
        {
            Pagina = 0;
            msg.Text = "";
            Carregar();
        }

        private void Editar(int id)
        {
            msg.Text = "";
            msgModal.Text = "";

            var t = svc.Obter(Modulo, id, Autor);
            if (t.Rows.Count == 0)
            {
                msg.Text = "Registro não encontrado.";
                return;
            }

            var r = t.Rows[0];
            Id = id;

            if (categoria != null)
            {
                var modelo = svc.Obter("Modelos", Convert.ToInt32(r["ModeloId"]), Autor);
                if (modelo.Rows.Count == 0)
                    return;

                categoria.SelectedValue = modelo.Rows[0]["CategoriaId"].ToString();
                CarregarModelos();
            }

            foreach (var c in campos)
            {
                if (c.Value is TextBox)
                    ((TextBox)c.Value).Text = Convert.ToString(r[c.Key], CultureInfo.GetCultureInfo("pt-BR"));
                else if (c.Value is CheckBox)
                    ((CheckBox)c.Value).Checked = (bool)r[c.Key];
                else
                    ((DropDownList)c.Value).SelectedValue = r[c.Key].ToString();
            }

            AbrirModal();
        }

        private void Salvar(object s, EventArgs e)
        {
            msg.Text = "";

            Executar(true, () =>
            {
                var v = new Dictionary<string, string>();

                foreach (var c in campos)
                {
                    if (c.Value is TextBox)
                        v[c.Key] = ((TextBox)c.Value).Text;
                    else if (c.Value is CheckBox)
                        v[c.Key] = ((CheckBox)c.Value).Checked.ToString();
                    else
                        v[c.Key] = ((DropDownList)c.Value).SelectedValue;
                }

                svc.Salvar(Modulo, Id, v, Autor, Request.UserHostAddress);
                Limpar();
                Pagina = 0;
                Carregar();
                msg.Text = "Registro salvo com sucesso.";
            });
        }

        private void Comando(object s, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Remover")
                return;

            Executar(false, () =>
            {
                int id = Convert.ToInt32(grid.DataKeys[Convert.ToInt32(e.CommandArgument)].Value);
                svc.Excluir(Modulo, id, Autor, Request.UserHostAddress);
                Limpar();
                Pagina = 0;
                Carregar();
                msg.Text = "Operação concluída.";
            });
        }

        private void Executar(bool noModal, Action a)
        {
            try
            {
                a();
            }
            catch (ArgumentException)
            {
                Erro(noModal, "Verifique os campos obrigatórios e valores informados.");
            }
            catch (InvalidOperationException)
            {
                Erro(noModal, "Registro indisponível. Atualize a consulta.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    Erro(noModal, "Operação impedida por relacionamento ou restrição do banco.");
                else if (ex.Number == 2601 || ex.Number == 2627)
                    Erro(noModal, "Registro duplicado.");
                else
                    throw;
            }
        }

        private void Erro(bool noModal, string mensagem)
        {
            if (noModal)
            {
                msgModal.Text = mensagem;
                AbrirModal();
            }
            else
            {
                msg.Text = mensagem;
            }
        }

        private void AbrirModal()
        {
            ClientScript.RegisterStartupScript(GetType(), "abrirModal",
                "window.addEventListener('load', function () {" +
                " bootstrap.Modal.getOrCreateInstance(document.getElementById('modal')).show();" +
                " });", true);
        }
    }
}
