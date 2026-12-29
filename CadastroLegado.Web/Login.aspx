
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="CadastroLegado.Web.Login" %>

<!DOCTYPE html>
<html lang="pt-br">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport"
          content="width=device-width, initial-scale=1.0" />

    <title>Login | CadastroLegado</title>

    <style>
        :root {
            --primary: #1d4ed8;
            --primary-dark: #1e40af;
            --navy: #172554;
            --muted: #64748b;
            --border: #cbd5e1;
            --danger: #b91c1c;
        }

        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            min-height: 100vh;
            min-height: 100dvh;
            font-family: "Segoe UI", Arial, sans-serif;
            background: linear-gradient(
                135deg,
                #f8fafc 0%,
                #e2e8f0 100%
            );
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 20px;
        }

        .login-card {
            width: 100%;
            max-width: 420px;
            background: #fff;
            border-radius: 16px;
            padding: 36px;
            box-shadow: 0 15px 45px rgba(15, 23, 42, .10);
        }

        .brand {
            display: flex;
            align-items: center;
            gap: 14px;
            margin-bottom: 28px;
        }

        .brand-icon {
            width: 52px;
            height: 52px;
            background: #dbeafe;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: var(--primary);
            font-size: 26px;
            font-weight: bold;
        }

        h1 {
            margin: 0;
            color: var(--navy);
            font-size: 26px;
        }

        .subtitle {
            color: var(--muted);
            font-size: 14px;
            margin: 5px 0 0;
        }

        .form-group {
            margin-bottom: 18px;
        }

        .form-label {
            display: block;
            color: #334155;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 7px;
        }

        .campo {
            width: 100%;
            height: 46px;
            padding: 11px 13px;
            border: 1px solid var(--border);
            border-radius: 8px;
            font-size: 15px;
            outline: none;
            transition: border-color .2s, box-shadow .2s;
        }

        .campo:focus {
            border-color: var(--primary);
            box-shadow: 0 0 0 3px rgba(29, 78, 216, .12);
        }

        .password-container {
            position: relative;
        }

        .password-container .campo {
            padding-right: 72px;
        }

        .toggle-password {
            position: absolute;
            right: 10px;
            top: 50%;
            transform: translateY(-50%);
            border: 0;
            background: transparent;
            color: var(--primary);
            cursor: pointer;
            font-size: 13px;
            padding: 8px;
        }

        .btn-entrar {
            width: 100%;
            height: 48px;
            background: var(--primary);
            color: white;
            border: none;
            border-radius: 8px;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            margin-top: 8px;
            transition: background-color .2s;
        }

        .btn-entrar:hover {
            background: var(--primary-dark);
        }

        .btn-entrar:disabled {
            opacity: .7;
            cursor: wait;
        }

        .mensagem-container {
            margin-top: 18px;
            padding: 12px;
            background: #fef2f2;
            border: 1px solid #fecaca;
            border-radius: 8px;
            color: var(--danger);
            font-size: 13px;
            line-height: 1.5;
        }

        .mensagem-container:empty {
            display: none;
        }

        .erro {
            color: var(--danger);
        }

        .seguranca {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 7px;
            margin-top: 25px;
            color: var(--muted);
            font-size: 12px;
            text-align: center;
        }

        .footer {
            text-align: center;
            margin-top: 20px;
            font-size: 12px;
            color: #94a3b8;
        }

        @media (max-width: 480px) {
            .login-card {
                padding: 26px 22px;
            }

            h1 {
                font-size: 23px;
            }
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div class="login-card">

            <div class="brand">
                <div class="brand-icon"
                     aria-hidden="true">
                    &#128274;
                </div>

                <div>
                    <h1>CadastroLegado</h1>
                    <p class="subtitle">
                        Acesso seguro ao sistema
                    </p>
                </div>
            </div>

            <div class="form-group">
                <asp:Label
                    ID="lblUsuario"
                    runat="server"
                    AssociatedControlID="txtLogin"
                    CssClass="form-label"
                    Text="Usuário" />

                <asp:TextBox
                    ID="txtLogin"
                    runat="server"
                    CssClass="campo"
                    MaxLength="80"
                    autocomplete="username"
                    placeholder="Digite seu usuário" />
            </div>

            <div class="form-group">
                <asp:Label
                    ID="lblSenha"
                    runat="server"
                    AssociatedControlID="txtSenha"
                    CssClass="form-label"
                    Text="Senha" />

                <div class="password-container">
                    <asp:TextBox
                        ID="txtSenha"
                        runat="server"
                        TextMode="Password"
                        CssClass="campo"
                        autocomplete="current-password"
                        placeholder="Digite sua senha" />

                    <button
                        type="button"
                        class="toggle-password"
                        id="btnMostrarSenha"
                        aria-label="Mostrar senha"
                        aria-pressed="false"
                        onclick="alternarSenha()">
                        Mostrar
                    </button>
                </div>
            </div>

            <asp:Button
                ID="btnEntrar"
                runat="server"
                Text="Entrar"
                CssClass="btn-entrar"
                OnClick="btnEntrar_Click"
                OnClientClick="return prepararEnvio();" />

            <div class="mensagem-container"
                 id="mensagemContainer"
                 runat="server"
                 visible="false">

                <asp:Label
                    ID="lblMensagem"
                    runat="server"
                    CssClass="erro"
                    role="alert" />
            </div>

            <div class="seguranca">
                <span aria-hidden="true">&#128274;</span>
                <span>
                    Conexão protegida e autenticação segura
                </span>
            </div>

            <div class="footer">
                &copy; <%= DateTime.Now.Year %>
                CadastroLegado
            </div>

        </div>
    </form>

    <script>
        function alternarSenha() {
            var campo = document.getElementById(
                '<%= txtSenha.ClientID %>'
            );

            var botao = document.getElementById(
                'btnMostrarSenha'
            );

            var mostrando = campo.type === 'password';

            campo.type = mostrando ? 'text' : 'password';
            botao.textContent = mostrando ? 'Ocultar' : 'Mostrar';
            botao.setAttribute(
                'aria-pressed',
                mostrando ? 'true' : 'false'
            );
            botao.setAttribute(
                'aria-label',
                mostrando ? 'Ocultar senha' : 'Mostrar senha'
            );
        }

        function prepararEnvio() {
            var login = document.getElementById(
                '<%= txtLogin.ClientID %>'
            );

            var senha = document.getElementById(
                '<%= txtSenha.ClientID %>'
            );

            if (!login.value.trim() || !senha.value) {
                return true;
            }

            var botao = document.getElementById(
                '<%= btnEntrar.ClientID %>'
            );

            botao.value = 'Validando acesso...';

            // Não desabilitamos o botão aqui:
            // o ASP.NET WebForms precisa enviar o
            // postback normalmente.
            return true;
        }
    </script>
</body>
</html>
