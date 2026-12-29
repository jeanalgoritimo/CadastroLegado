# CadastroLegado — versão revisada

ASP.NET WebForms 4.8, ADO.NET, SQL Server LocalDB. Preserva os quatro projetos originais.

## Instalação
1. Faça backup da pasta original e do banco. Extraia em outra pasta.
2. No SSMS conecte a `(localdb)\MSSQLLocalDB` e execute `Banco/01_Estrutura.sql`. O script cria objetos ausentes, sem apagar dados. Não corrige automaticamente esquemas existentes divergentes.
3. Abra `CadastroLegado.slnx` no Visual Studio com suporte a SLNX, workload ASP.NET e desenvolvimento web e Developer Pack .NET Framework 4.8. Para VS sem SLNX, abra os quatro csproj em uma solução nova.
4. Restaure os pacotes NuGet (packages.config) e recompile a solução. As pastas bin/obj/.vs e packages foram omitidas intencionalmente.
5. Se já existe administrador ativo, use-o. Caso contrário, execute CadastroLegado.Setup como projeto de inicialização e informe nome, login único e senha de 12 a 128 caracteres. Não há senha padrão. Setup e Web devem apontar para o mesmo banco.
6. Defina CadastroLegado.Web como projeto de inicialização, use IIS Express com HTTPS e abra Login.aspx. A porta pode mudar.

## Recursos
- Autenticação PBKDF2-SHA256 e bloqueio existente de cinco tentativas por 15 minutos.
- Administração de usuários: busca, inclusão, edição, perfil, redefinição de senha e exclusão lógica por inativação. Login imutável na edição. Limite de 500 resultados por busca. Não permite remover o próprio acesso administrativo.
- Auditoria paginada, filtros UTC, indicadores e exportação CSV da página atual. Alterações administrativas e respectivo evento gravados na mesma transação.
- Revalidação de conta ativa nas requisições WebForms, autorização administrativa e vínculo do ViewState à sessão. Logout via botão POST.

## Roteiro de aceite (executar no Windows)
- [ ] Restaurar NuGet e recompilar Dados, Negocio, Setup e Web; zero erros.
- [ ] Banco existente mantém registros; script pode ser executado novamente.
- [ ] Setup cria administrador ativo; login e logout funcionam.
- [ ] Cinco senhas erradas bloqueiam login; após 15 minutos, acesso volta com senha correta.
- [ ] Criar usuário comum, editar nome, redefinir senha e inativar; login duplicado rejeitado.
- [ ] Usuário comum não acessa Usuarios.aspx nem Auditoria.aspx por URL ou postback.
- [ ] Administrador não consegue inativar ou rebaixar a própria conta.
- [ ] Conta inativada perde acesso na próxima requisição; reativação e login funcionam.
- [ ] Auditoria mostra operações, filtros, paginação e CSV abre no Excel.
- [ ] Testar postback em duas sessões distintas e logout.

## Limitações
Não houve compilação ou execução neste ambiente Linux: WebForms/IIS e LocalDB exigem validação Windows. Foram verificadas estaticamente as inclusões de arquivos nos csproj. O problema anterior do tipo AuditoriaConsultaResultado não pôde ser reproduzido; o arquivo e a referência já estavam corretos no ZIP. A versão remove os assemblies antigos e exige rebuild. Não é certificação de segurança de produção. Ainda são necessários testes automatizados, revisão de dependências, limitação de requisições por IP, revogação central de sessões (inclusive após troca de senha), gestão de segredos, backup, monitoramento e configuração IIS/SQL de produção. A exportação é CSV da página, não XLSX integral. Não foi realizada publicação em VPS.
