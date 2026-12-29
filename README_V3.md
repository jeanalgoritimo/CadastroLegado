# CadastroLegado V3
Base: CadastroLegado_Atualizado.zip. Banco informado pelo usuário. Todos os módulos comerciais e bloqueios são exclusivos de administradores por padrão. Usuários comuns mantêm acesso à página inicial. Não há alteração automática de dados na inicialização.

## Instalação
Faça backup do banco e projeto. Extraia em nova pasta. No SSMS execute Banco/01_Estrutura.sql e Banco/02_Comercial.sql (somente criação de objetos ausentes e adição de Id em instalações antigas). Configure a conexão em Web.config e Setup/App.config. Abra CadastroLegado.slnx no Visual Studio 2022 atualizado, restaure NuGet, recompile e execute Web via HTTPS. Para banco existente não execute Setup sem necessidade.

## Testes manuais
Login administrador; criar categoria, fornecedor, modelo e produto nessa ordem; testar seleção em cascata; editar preço com vírgula; estoque negativo deve falhar; excluir categoria vinculada deve falhar; inativar produto e reativar na edição; cadastrar cliente; pesquisar e paginar; consultar auditoria (eventos CADASTRO_INCLUSAO, CADASTRO_EDICAO, CADASTRO_EXCLUSAO, LOGIN_DESBLOQUEADO aparecem no filtro Todos); desbloquear login de teste; testar acesso direto como usuário comum (403). Conferir preservação dos dados anteriores. Não executado em Windows neste ambiente.

## Limites
Exportação CSV existente da auditoria apenas; módulos comerciais não possuem exportação. Exclusão física de clientes, categorias, modelos e fornecedores quando permitida pelas FKs; produtos são inativados. Estoque é saldo editável, não movimentação de estoque. Não há vendas, pedidos ou financeiro no esquema informado. CNPJ/documento são campos textuais, sem validação de dígitos. Auditoria de inclusão registra módulo, não ID gerado. Não homologado para produção.
