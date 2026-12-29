<%@ Page Title="Auditoria de Segurança"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Auditoria.aspx.cs"
    Inherits="CadastroLegado.Web.Auditoria" %>

<asp:Content
    ID="ConteudoPrincipal"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
        .auditoria-card {
            border: 1px solid #e2e8f0;
            border-radius: 10px;
            padding: 20px;
            background: #fff;
            margin-bottom: 20px;
        }

        .auditoria-numero {
            font-size: 28px;
            font-weight: 700;
            color: #172554;
        }

        .auditoria-legenda {
            color: #64748b;
            font-size: 14px;
        }

        .auditoria-grid {
            width: 100%;
            border-collapse: collapse;
        }

        .auditoria-grid th {
            background: #172554;
            color: white;
            padding: 12px;
        }

        .auditoria-grid td {
            padding: 10px;
            border-bottom: 1px solid #e2e8f0;
        }
    </style>

    <div class="container mt-4">

        <h2>Auditoria de Segurança</h2>
        <p class="text-muted">
            Monitoramento de autenticação e bloqueios.
        </p>

        <div class="auditoria-card">
            <div class="row g-3">

                <div class="col-md-3">
                    <label class="form-label">Usuário</label>
                    <asp:TextBox
                        ID="txtFiltroLogin"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="80" />
                </div>

                <div class="col-md-3">
                    <label class="form-label">Evento</label>
                    <asp:DropDownList
                        ID="ddlTipoEvento"
                        runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="Todos" Value="" />
                        <asp:ListItem Text="Login com sucesso"
                            Value="LOGIN_SUCESSO" />
                        <asp:ListItem Text="Login inválido"
                            Value="LOGIN_FALHA" />
                        <asp:ListItem Text="Conta bloqueada"
                            Value="CONTA_BLOQUEADA" />
                        <asp:ListItem Text="Login bloqueado"
                            Value="LOGIN_BLOQUEADO" />
                        <asp:ListItem Text="Usuário criado" Value="USUARIO_CRIADO" />
                        <asp:ListItem Text="Usuário alterado" Value="USUARIO_ALTERADO" />
                        <asp:ListItem Text="Auditoria exportada" Value="AUDITORIA_EXPORTADA" />
                        <asp:ListItem Text="Logout"
                            Value="LOGOUT" />
                    <asp:ListItem Text="CADASTRO_INCLUSAO" Value="CADASTRO_INCLUSAO" /><asp:ListItem Text="CADASTRO_EDICAO" Value="CADASTRO_EDICAO" /><asp:ListItem Text="CADASTRO_EXCLUSAO" Value="CADASTRO_EXCLUSAO" /><asp:ListItem Text="LOGIN_DESBLOQUEADO" Value="LOGIN_DESBLOQUEADO" /></asp:DropDownList>
                </div>

                <div class="col-md-3">
                    <label class="form-label">Data inicial (UTC)</label>
                    <asp:TextBox
                        ID="txtDataInicio"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control" />
                </div>

                <div class="col-md-3">
                    <label class="form-label">Data final (UTC)</label>
                    <asp:TextBox
                        ID="txtDataFim"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control" />
                </div>

                <div class="col-12">
                    <asp:Button
                        ID="btnPesquisar"
                        runat="server"
                        Text="Pesquisar"
                        CssClass="btn btn-primary"
                        OnClick="btnPesquisar_Click" />

                    <asp:Button
                        ID="btnLimpar"
                        runat="server"
                        Text="Limpar"
                        CssClass="btn btn-outline-secondary ms-2"
                        OnClick="btnLimpar_Click" />
                </div>

            </div>
        </div>

        <asp:Label
            ID="lblErro"
            runat="server"
            CssClass="text-danger d-block mb-3" />

        <div class="row g-3 mb-4">

            <div class="col-md-4">
                <div class="auditoria-card">
                    <div class="auditoria-numero">
                        <asp:Label ID="lblSucessos" runat="server"
                            Text="0" />
                    </div>
                    <div class="auditoria-legenda">
                        Logins com sucesso
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="auditoria-card">
                    <div class="auditoria-numero">
                        <asp:Label ID="lblFalhas" runat="server"
                            Text="0" />
                    </div>
                    <div class="auditoria-legenda">
                        Tentativas inválidas
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="auditoria-card">
                    <div class="auditoria-numero">
                        <asp:Label ID="lblBloqueios" runat="server"
                            Text="0" />
                    </div>
                    <div class="auditoria-legenda">
                        Eventos de bloqueio
                    </div>
                </div>
            </div>

        </div>

        <div class="auditoria-card">

            <h5>Histórico de eventos</h5>
<asp:Button ID="btnExportar" runat="server" Text="Exportar página CSV" CssClass="btn btn-outline-primary mb-3" OnClick="Exportar" />

            <div class="table-responsive">
                <asp:GridView
                    ID="gvAuditoria"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="auditoria-grid"
                    GridLines="None"
                    EmptyDataText="Nenhum evento encontrado.">

                    <Columns>
                        <asp:BoundField
                            DataField="Id"
                            HeaderText="ID" />

                        <asp:BoundField
                            DataField="Login"
                            HeaderText="Usuário" />

                        <asp:BoundField
                            DataField="TipoEvento"
                            HeaderText="Evento" />

                        <asp:BoundField
                            DataField="Descricao"
                            HeaderText="Descrição" />

                        <asp:BoundField
                            DataField="EnderecoIP"
                            HeaderText="IP" />

                        <asp:BoundField
                            DataField="DataEventoUtc"
                            HeaderText="Data UTC"
                            DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                    </Columns>

                </asp:GridView>
            </div>

            <div class="d-flex align-items-center gap-3 mt-3">
                <asp:Button
                    ID="btnAnterior"
                    runat="server"
                    Text="Anterior"
                    CssClass="btn btn-outline-primary"
                    OnClick="btnAnterior_Click" />

                <asp:Label
                    ID="lblPaginacao"
                    runat="server" />

                <asp:Button
                    ID="btnProximo"
                    runat="server"
                    Text="Próximo"
                    CssClass="btn btn-outline-primary"
                    OnClick="btnProximo_Click" />
            </div>

        </div>
    </div>

</asp:Content>
