<%@ Page Title="Usuários" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="CadastroLegado.Web.Usuarios" %>

<asp:Content ID="Conteudo" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Administração de usuários</h2>
    <p class="text-muted">Cadastro, edição, redefinição de senha e inativação.</p>

    <asp:Label ID="lblMensagem" runat="server" CssClass="d-block mb-3" />

    <div class="mb-3">
        <asp:Button ID="btnNovo" runat="server" Text="Novo usuário" CssClass="btn btn-primary" OnClick="Novo" />
    </div>

    <asp:Panel runat="server" DefaultButton="btnBuscar" CssClass="d-flex gap-2 mb-3">
        <asp:TextBox ID="txtFiltro" runat="server" MaxLength="120" CssClass="form-control" placeholder="Buscar nome ou login" />
        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" OnClick="Buscar" />
    </asp:Panel>

    <p class="text-muted">Até 500 resultados por busca.</p>
    <div class="table-responsive">
        <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" DataKeyNames="Id" CssClass="table table-striped" OnSelectedIndexChanged="Selecionar" EmptyDataText="Nenhum usuário encontrado.">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="ID" />
                <asp:BoundField DataField="Nome" HeaderText="Nome" />
                <asp:BoundField DataField="Login" HeaderText="Login" />
                <asp:BoundField DataField="Perfil" HeaderText="Perfil" />
                <asp:CheckBoxField DataField="Ativo" HeaderText="Ativo" />
                <asp:CommandField ShowSelectButton="true" SelectText="Editar" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="modal fade" id="modalUsuario" tabindex="-1" aria-labelledby="tituloModal" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <asp:Panel runat="server" CssClass="modal-content" DefaultButton="btnSalvar">
                <div class="modal-header">
                    <h5 class="modal-title" id="tituloModal">Cadastro de usuário</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Fechar"></button>
                </div>
                <div class="modal-body">
                    <asp:Label ID="lblMensagemModal" runat="server" CssClass="d-block text-danger mb-3" EnableViewState="false" />
                    <div class="row g-3">
                        <div class="col-md-6">
                            <asp:Label runat="server" AssociatedControlID="txtNome" Text="Nome" />
                            <asp:TextBox ID="txtNome" runat="server" MaxLength="120" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <asp:Label runat="server" AssociatedControlID="txtLogin" Text="Login" />
                            <asp:TextBox ID="txtLogin" runat="server" MaxLength="80" CssClass="form-control" />
                        </div>
                        <div class="col-12">
                            <asp:Label runat="server" AssociatedControlID="txtSenha" Text="Senha (12 a 128 caracteres; vazio mantém a atual na edição)" />
                            <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" MaxLength="128" CssClass="form-control" autocomplete="new-password" />
                        </div>
                        <div class="col-md-8">
                            <asp:Label runat="server" AssociatedControlID="ddlPerfil" Text="Perfil" />
                            <asp:DropDownList ID="ddlPerfil" runat="server" CssClass="form-select">
                                <asp:ListItem>Usuario</asp:ListItem>
                                <asp:ListItem>Administrador</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4 d-flex align-items-end">
                            <asp:CheckBox ID="chkAtivo" runat="server" Text="Ativo" Checked="true" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnSalvar" runat="server" Text="Salvar" CssClass="btn btn-primary" OnClick="Salvar" />
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>